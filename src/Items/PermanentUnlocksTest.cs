using BluePrinceArchipelago;
using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Rooms;
using BluePrinceArchipelago.Utils;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using UnityEngine;
using System.Collections.Generic;
using BluePrinceArchipelago.Resources;
using BluePrinceArchipelago.Rooms.RoomHandlers;

namespace BluePrinceArchipelago.Items
{
	public abstract class PermanentUnlockTest(string name, List<string> prerequisiteLocations) : ArchipelagoItem(name, 1)
	{
		private readonly List<string> _prerequisiteLocations = prerequisiteLocations ?? [];
		private bool _prerequisiteSatified = false;

		/// <summary>
		///     Checks if all the prerequisites are met
		/// </summary>
		/// <returns></returns>
		public bool PrerequisitesSatisfied()
		{
			if (_prerequisiteSatified)
			{
				return true;
			}
			foreach (string location in _prerequisiteLocations)
			{
				if (!IsPrerequisiteSatisfied(location))
				{
					return false;
				}
			}
			_prerequisiteSatified = true;
			return true;
		}

		/// <summary>
		///     Register itself to the unmet prerequisite locations for mid-run unlocks.
		/// </summary>
		private void RegisterUnlockToUnmetPrerequisites()
		{
			foreach (string location in _prerequisiteLocations)
            {
                if (!IsPrerequisiteSatisfied(location))
                {
                    ArchipelagoClient.LocationManager.RegisterUnlock(this, location);
                }
            }
        }

        private static bool IsPrerequisiteSatisfied(string location)
        {
            return ArchipelagoClient.LocationManager.IsLocationChecked(location);
        }

        /// <summary>
        ///     Triggered when a prerequisite is met and the item has been unlocked. Useful for mid-run unlocks.
        /// </summary>
        public void OnPrerequisiteCompleted()
		{
			Logging.LogWarning("1 prerequisite completed, re-checking", "DEBUG PERM");
			if (PrerequisitesSatisfied())
			{
                Logging.LogWarning("Trigering unlock", "DEBUG PERM");
                Unlock(); //TODO: Unlock?
			}
		}

		/// <summary>
		///     Run the code that prevents the default behaviour.
		/// </summary>
		public abstract void PreventDefault();

		/// <summary>
		///     A function for simulating the effect of the unlock. Used when the unlock is received at the start of a day.
		/// </summary>
		public virtual void ApplyEffects() { }

		/// <summary>
		///     Concrete unlock behavior. Prerequisites already checked.
		/// </summary>
		public abstract void Unlock();

		public override void AddToWorld()
		{
			if (!PrerequisitesSatisfied())
			{
				Logging.LogWarning("Prerequisite un-met registering", "DEBUG PERM");
				RegisterUnlockToUnmetPrerequisites();
				/*
				 * Here there should be a PreventDefault() call to ensure the permanent addition won't open naturally
				 * but due to the current implementation this is unnecessary in will perserve cinematics in some cases.
				 */
				return;
			}
			Logging.LogWarning("Trigering unlock", "DEBUG PERM");
			Unlock();
		}

		/// <summary>
		///		Triggered when the associated room is drafted. To associate a room use RoomHandler.RegisterUnlock().
		/// </summary>
		public virtual void OnRoomDrafted(GameObject roomInstance) { }
	}

	/// <summary>
	///     The Apple Orchard PermanentUnlock.
	/// </summary>
	public class AppleOrchardTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
	{
		public override void Unlock()
		{
			PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
			appleOrchard.GetState("State 4")?.EnableActionsOfType<SendEvent>();
			PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
			appleOrchardButton.GetState("Check Code").ChangeTransition("FINISHED", "Collider's Off");

			appleOrchardButton.SendEvent("activate");
			//TODO: If this above works, send Orchard Gate Location.

            // Log the Unlock of the Apple Orchard to Stats.
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Orchard_Unlocked);
			// Set the Bool in the global persistent Manager to true.
			ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = true;
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
		}

		public override void PreventDefault()
		{
			ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = false;
			// Unlocks the Gate (this one seems to do it without sounds).
			PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
			PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
			appleOrchardButton.GetState("Check Code").RemoveTransition("FINISHED");
			appleOrchardButton.GetState("Check Code").AddTransition("FINISHED", "Won't Open");
			appleOrchard.GetState("State 4")?.DisableActionsOfType<SendEvent>();
			appleOrchard.GetState("State 4")?.AddAction(CustomFsmMethodManager.GetCallMethod("AppleOrchardGateUnlock"));
		}

		/// <summary>
		///     A function for simulating the effect of the unlock. Used when the unlock is received at the start of a day.
		/// </summary>
		public override void ApplyEffects()
		{
			ResourceManager.AdjustSteps(20);
		}

	}

	/// <summary>
	///     The West Gate Path Permanent Unlock Object.
	/// </summary>
	public class WestGatePathTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
	{
		public override void PreventDefault()
		{
			PlayMakerFSM GateOpened = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
			PlayMakerFSM GateClosed = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
			FsmState GateIsClosed = GateOpened.AddState("GATE IS CLOSED");
			GateIsClosed.RemoveTransitionsTo("FINISHED");
			FsmTransition off = GateIsClosed.AddTransition("off", "Off");
			//GateIsClosed.AddAction(CustomFsmMethodManager.GetCallMethod("WestGatePathUnlock")); //TODO: Hook Garage
			GateIsClosed.AddAction(new Wait() { time = 3.3f, finishEvent = off.FsmEvent, realTime = false });
			GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS CLOSED");
			GateOpened.GetState("Off").ChangeTransition("click", "GATE IS CLOSED");
		}

		public override void Unlock()
		{
			PlayMakerFSM GateOpened = GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened").GetComponent<PlayMakerFSM>();
			GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS OPENED");
			GateOpened.GetState("Off").ChangeTransition("click", "GATE IS OPENED");
			ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.West_Path_Gate_Unlocked);
			ModInstance.GlobalPersistentManager.GetBoolVariable("West Gate Open").Value = true;
			//Run code to open gate.
			GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened")?.GetComponent<PlayMakerFSM>()?.SendEvent("Begin");
		}
	}

	/// <summary>
	///     The Gemstone Caverns Permanent Unlock.
	/// </summary>
	public class GemstoneCavernsTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
	{
		private List<GameObject> _roomInstances = []; //TODO : have a list for multiple instances?

		public override void Unlock()
		{
            foreach (GameObject roomInstance in _roomInstances)
            {
				FsmState State2 = roomInstance.transform.Find("_GAMEPLAY/Giant Switch/Giant Switch Lever").GetComponent<PlayMakerFSM>().GetState("State 2");
				State2.EnableAction(2);
				State2.RemoveLastActionOfType<CallMethod>();
			}
			GameObject.Find("CULL GRID - GROUNDS/UNDERGROUND/Cull - Gemstone Cavern (once revealed)")?.SetActive(true);
			// Activate Permanent Additions
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
			// Activate Gemstone Caverns Icon
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/4/Gemstone Cavern Icon")?.SetActive(true);
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/Gemstone Cavern Icon")?.SetActive(true);
			// Activate and deactivate the required game objects.
			GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/FAR CULL/_GAMEPLAY do not bake/Gemstone DOOR/Cave Door")?.SetActive(false);

			//This is set false by the FSM but needs to be set true. However if the player is too close this will not be rendered properly.
			//May add a proximity check later.
			GameObject.Find("TERRAIN/EAST SECTOR/_GEM CAVE")?.SetActive(true);
			// Set the Bool in the Global Persistent Manager to true.
			ModInstance.GlobalPersistentManager.GetBoolVariable("Gemstone Cavern Open").Value = true;
		}

		public override void OnRoomDrafted(GameObject roomInstance)
		{
			Logging.LogWarning($"OnRoomDrafted : {Name}", "DEBUG PERM");
			_roomInstances.Add(roomInstance);
			SendEventByName unfreeze = new SendEventByName()
			{
				eventTarget = new FsmEventTarget()
				{
					target = FsmEventTarget.EventTarget.GameObject,
					gameObject = new FsmOwnerDefault()
					{
						gameObject = GameObject.Find("__SYSTEM/FPS Home/FPSController - Prince"),
						ownerOption = OwnerDefaultOption.SpecifyGameObject
					},
					fsmName = "FSM",
					sendToChildren = false,
					excludeSelf = false
				},
				sendEvent = "UnFreeze",
				delay = 0f,
				everyFrame = false
			};
			FsmState State2 = roomInstance.transform.Find("_GAMEPLAY/Giant Switch/Giant Switch Lever").GetComponent<PlayMakerFSM>().GetState("State 2");
			if (!_isUnlocked)
			{
				// This code may needs to be run after the utility closet has been spawned.
				State2.DisableAction(2);
			}
			State2.AddAction(CustomFsmMethodManager.GetCallMethod("UtilityClosetLeverTriggered"));
			State2.AddAction(unfreeze);
		}

		public override void PreventDefault()
		{
			RoomHandler.RegisterUnlock(this, ROOM.UTILITY_CLOSET);
		}

		/// <summary>
		///     Apply the effects of the Gemstone Caverns. For if it's unlocked during day start.
		/// </summary>
		public override void ApplyEffects()
		{
			ResourceManager.AdjustGems(2);
		}
	}

	/// <summary>
	///     The Black Bridge Grotto Permanent Unlock Object.
	/// </summary>
	public class BlackBridgeGrottoTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
	{

		public List<GameObject> _roomInstances = [];
		public override void Unlock()
		{
            foreach (GameObject roomInstance in _roomInstances)
            {
				PlayMakerFSM LabMachine = roomInstance.transform.Find("_GAMEPLAY/Lab Machine").GetComponent<PlayMakerFSM>();
				FsmState State12 = LabMachine.GetState("State 12");
				State12.EnableAction(1);
				State12.EnableAction(4);
				State12.RemoveAction(7);
			}
			// Only 90% sure this is the correct event.
			ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Blackbridge_Powered);
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
			// Activate Gemstone Caverns Icon
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/4/BlackBridge Grotto Icon")?.SetActive(true);
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/BlackBridge Grotto Icon")?.SetActive(true);
			GameObject.Find("CULL GRID - GROUNDS/UNDERGROUND/Cull - Grotto (once revealed)")?.SetActive(true);
			GameObject.Find("TERRAIN/DRIVE SECTOR/HIDE FROM HOUSE/_GAMEPLAY/")?.SetActive(true);
			GameObject.Find("TERRAIN/EAST SECTOR/_GROTTO").SetActive(true);
			ModInstance.GlobalPersistentManager.GetBoolVariable("Grotto Open").Value = true;
		}

		public override void OnRoomDrafted(GameObject roomInstance)
		{
			Logging.LogWarning($"OnRoomDrafted : {Name}", "DEBUG PERM");
			_roomInstances.Add(roomInstance);
			SendEventByName unfreeze = new SendEventByName()
			{
				eventTarget = new FsmEventTarget()
				{
					target = FsmEventTarget.EventTarget.GameObject,
					gameObject = new FsmOwnerDefault()
					{
						gameObject = GameObject.Find("__SYSTEM/FPS Home/FPSController - Prince"),
						ownerOption = OwnerDefaultOption.SpecifyGameObject
					},
					fsmName = "FSM",
					sendToChildren = false,
					excludeSelf = false
				},
				sendEvent = "UnFreeze",
				delay = 0f,
				everyFrame = false
			};
			PlayMakerFSM LabMachine = roomInstance.transform.Find("_GAMEPLAY/Lab Machine").GetComponent<PlayMakerFSM>();
			FsmState State12 = LabMachine.GetState("State 12");
			State12.DisableAction(1);
			State12.DisableAction(4);
			State12.InsertAction(CustomFsmMethodManager.GetCallMethod("LaboratoryPuzzleSolved"), 4);
			State12.AddAction(unfreeze);
		}
			
		public override void PreventDefault()
		{
			RoomHandler.RegisterUnlock(this, ROOM.LABORATORY);
		}
	}

	/// <summary>
	///     The Satellite Dish Permanent Unlock Object.
	/// </summary>
	public class SatelliteDishTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
	{
		public override void Unlock()
		{
			PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
			FsmState boolCheck = pt2.GetState("State 7");
			boolCheck.EnableActionsOfType<BoolTest>();

			boolCheck.DisableFirstActionOfType<SendEvent>();
			ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Satellite_Raised);
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
			// Activate Satellite Dish Icon
			GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/Satellite Dish Icon")?.SetActive(true);
			GameObject.Find("TERRAIN/_GAMEPLAY (terrain)/sdish/MOVE UP B").SetActive(true);
			GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2");
			ModInstance.GlobalPersistentManager.GetBoolVariable("Satellite").Value = true;
		}

		public override void PreventDefault()
		{
			PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
			FsmState boolCheck = pt2.GetState("State 7");
			boolCheck.RemoveTransitionsTo("FINISHED");
			boolCheck.DisableActionsOfType<BoolTest>();
			boolCheck.AddAction(CustomFsmMethodManager.GetCallMethod("SatelliteRaised")); //TODO: Re-make the custom FSM method
		}
	}
}