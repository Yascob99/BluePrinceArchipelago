using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Utils;
using BluePrinceArchipelago.Resources;
using BluePrinceArchipelago.Rooms.RoomHandlers;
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


namespace BluePrinceArchipelago.Items
{
	public abstract class PermanentUnlock(string name, List<string> prerequisiteLocations) : ArchipelagoItem(name, 1)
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
			if (PrerequisitesSatisfied())
			{
                Unlock();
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
				RegisterUnlockToUnmetPrerequisites();
				PreventDefault();
				return;
			}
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
	public class AppleOrchard(string name, List<string> prerequisiteLocations = null) : PermanentUnlock(name, prerequisiteLocations)
	{
		public override void Unlock()
        {
            UpdateGlobalVariable();
            ActivateIcon();
            PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
            ReactivateGateOpening(appleOrchardButton);
            UnlockOrchardGate(appleOrchardButton);
        }

        private static void ActivateIcon()
        {
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
        }

        private static void UnlockOrchardGate(PlayMakerFSM appleOrchardButton)
        {
            ArchipelagoClient.LocationManager.CheckLocation("Orchard Gate");
            appleOrchardButton.SendEvent("activate");
        }

        private static void ReactivateGateOpening(PlayMakerFSM appleOrchardButton)
        {
            PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
            appleOrchard.GetState("State 4")?.EnableActionsOfType<SendEvent>();
            appleOrchardButton.GetState("Check Code").ChangeTransition("FINISHED", "Collider's Off");
        }

        private static void UpdateGlobalVariable()
        {
            ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = true;
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Orchard_Unlocked);
        }

        public override void PreventDefault()
		{
			ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = false;
			// Lock the gate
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
	public class WestGatePath(string name, List<string> prerequisiteLocations = null) : PermanentUnlock(name, prerequisiteLocations)
	{
		public override void PreventDefault()
		{
			PlayMakerFSM GateOpened = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
			PlayMakerFSM GateClosed = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
			FsmState GateIsClosed = GateOpened.AddState("GATE IS CLOSED");
			GateIsClosed.RemoveTransitionsTo("FINISHED");
			FsmTransition off = GateIsClosed.AddTransition("off", "Off");
			GateIsClosed.AddAction(new Wait() { time = 3.3f, finishEvent = off.FsmEvent, realTime = false });
			GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS CLOSED");
			GateOpened.GetState("Off").ChangeTransition("click", "GATE IS CLOSED");
		}

		public override void Unlock()
        {
            UpdateGlobalVariable();
            ReactivateGateOpening();
            OpenGate();
        }

        private static void OpenGate()
        {
            GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened")?.GetComponent<PlayMakerFSM>()?.SendEvent("Begin");
        }

        private static void ReactivateGateOpening()
        {
            PlayMakerFSM GateOpened = GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened").GetComponent<PlayMakerFSM>();
            GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS OPENED");
            GateOpened.GetState("Off").ChangeTransition("click", "GATE IS OPENED");
        }

        private static void UpdateGlobalVariable()
        {
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.West_Path_Gate_Unlocked);
            ModInstance.GlobalPersistentManager.GetBoolVariable("West Gate Open").Value = true;
        }
    }

	/// <summary>
	///     The Gemstone Caverns Permanent Unlock.
	/// </summary>
	public class GemstoneCaverns(string name, List<string> prerequisiteLocations = null) : PermanentUnlock(name, prerequisiteLocations)
	{
		public override void Unlock()
        {
            UpdateGlobalVariable();
            ActivateIcon();
            OpenGate();
            ShowSurroundingTerrain();
        }

        private static void ShowSurroundingTerrain()
        {
            GameObject.Find("TERRAIN/EAST SECTOR/_GEM CAVE")?.SetActive(true);
        }

        private static void OpenGate()
        {
            GameObject.Find("CULL GRID - GROUNDS/UNDERGROUND/Cull - Gemstone Cavern (once revealed)")?.SetActive(true);
            GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/FAR CULL/_GAMEPLAY do not bake/Gemstone DOOR/Cave Door")?.SetActive(false);
        }

        private static void UpdateGlobalVariable()
        {
            ModInstance.GlobalPersistentManager.GetBoolVariable("Gemstone Cavern Open").Value = true;
        }

        private static void ActivateIcon()
        {
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/4/Gemstone Cavern Icon")?.SetActive(true);
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/Gemstone Cavern Icon")?.SetActive(true);
        }

        public override void OnRoomDrafted(GameObject roomInstance)
		{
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
	public class BlackBridgeGrotto(string name, List<string> prerequisiteLocations = null) : PermanentUnlock(name, prerequisiteLocations)
	{
		public override void Unlock()
        {
            UpdateGlobalVariable();
            ActivateIcon();
            OpenBlackbridgeDoor();
            UpdateColliders();
            UpdateMusic();
            ShowGrottoInterior();
        }

        /// <summary>
        /// Show grotto interior (in case the player is waiting in front of the door).
        /// </summary>
        private static void ShowGrottoInterior()
        {
            
            GameObject.Find("TERRAIN/DRIVE SECTOR/HIDE FROM HOUSE/_GAMEPLAY/")?.SetActive(true);
            GameObject.Find("TERRAIN/EAST SECTOR/_GROTTO")?.SetActive(true);
        }

        private static void UpdateMusic()
        {
            GameObject.Find("DAY/Music/Music Triggers - Grounds/In Fog We Are Lost Group/In Fog We Are Lost GROTTO")?.SetActive(true);
            GameObject.Find("DAY/Music/Music Triggers - Grounds/In Fog We Are Lost Group/In Fog We Are Lost NO GROTTO")?.SetActive(false);
        }

        private static void UpdateColliders()
        {
            GameObject.Find("CULL GRID - GROUNDS/UNDERGROUND/Cull - Grotto (once revealed)")?.SetActive(true);
            GameObject.Find("CULL GRID - GROUNDS/UNDERGROUND/Cull - Grotto")?.SetActive(false);
        }

        private static void OpenBlackbridgeDoor()
        {
            GameObject.Find("TERRAIN/DRIVE SECTOR/HIDE FROM HOUSE/_GAMEPLAY/Grotto Door")?.SetActive(false);
        }

        private static void ActivateIcon()
        {
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/4/BlackBridge Grotto Icon")?.SetActive(true);
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/BlackBridge Grotto Icon")?.SetActive(true);
        }

        private static void UpdateGlobalVariable()
        {
            ModInstance.GlobalPersistentManager.GetBoolVariable("Grotto Open").Value = true;
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Blackbridge_Powered);
        }

        public override void OnRoomDrafted(GameObject roomInstance)
        {
            ReplaceLaboratoryPuzzleWithLocation(roomInstance);
        }

        private static void ReplaceLaboratoryPuzzleWithLocation(GameObject roomInstance)
        {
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
	public class SatelliteDish(string name, List<string> prerequisiteLocations = null) : PermanentUnlock(name, prerequisiteLocations)
	{
		public override void Unlock()
        {
            UpdateGlobalVariable();
            ActivateIcon();
            ReactivateSatellite();
            UnlockSatellite();
        }

        private static void ReactivateSatellite()
        {
            PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
            FsmState boolCheck = pt2.GetState("State 7");
            boolCheck.EnableActionsOfType<BoolTest>();
            boolCheck.DisableFirstActionOfType<SendEvent>();
        }

        private static void UnlockSatellite()
        {
            GameObject.Find("TERRAIN/_GAMEPLAY (terrain)/sdish/MOVE UP B")?.SetActive(true);
            //GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2");
        }

        private static void UpdateGlobalVariable()
        {
            ModInstance.GlobalPersistentManager.GetBoolVariable("Satellite").Value = true;
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Satellite_Raised);
        }

        private static void ActivateIcon()
        {
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/Satellite Dish Icon")?.SetActive(true);
        }

        public override void PreventDefault()
		{
			PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
			FsmState boolCheck = pt2.GetState("State 7");
			boolCheck.RemoveTransitionsTo("FINISHED");
			boolCheck.DisableActionsOfType<BoolTest>();
			boolCheck.AddAction(CustomFsmMethodManager.GetCallMethod("RaisedSatellite"));
		}
	}

    public class AriesCourtSacredHour : PermanentUnlock
    {
        public AriesCourtSacredHour(string name, List<string> prerequisiteLocations = null) : base(name, prerequisiteLocations)
        {
            _isUnlocked = true; //TODO: Requires new Archipelago option/item to be fully handled. Defaults to already unlocked.
        }

        public override void PreventDefault()
        {
            //Vanilla Behavior
        }

        public override void Unlock()
        {
            RaiseClockInAriesCourt();
        }

        private static void RaiseClockInAriesCourt()
        {
            GameObject.Find("UNDERGROUND/Candle Room/_CULLABLE - candle room/_STATIC/cullabe - PRECiPICE/Chess Room/_GAMEPLAY/Castle Secret/GAMEPLAY/Poem Check").GetComponent<PlayMakerFSM>().SetState("Trigger");
        }
    }

    public class ClockTowerSacredHour : PermanentUnlock
    {
        public ClockTowerSacredHour(string name, List<string> prerequisiteLocations = null) : base(name, prerequisiteLocations)
        {
            _isUnlocked = true; //TODO: Requires new Archipelago option/item to be fully handled. Defaults to already unlocked.
        }

        public override void PreventDefault()
        {
            //Vanilla Behavior
        }

        public override void Unlock()
        {
            RoomHandler.RegisterUnlock(this, ROOM.CLOCK_TOWER);
        }

        public override void OnRoomDrafted(GameObject roomInstance)
        {
            OpenClockTowerSecretStairway(roomInstance);
        }

        private static void OpenClockTowerSecretStairway(GameObject roomInstance)
        {
            roomInstance.transform.Find("_CULLABLE/_Non Static/OUTER EDGE").gameObject.SetActive(true);
            roomInstance.transform.Find("_GAMEPLAY/TIME CHECK").gameObject.SetActive(false);
        }
    }
}