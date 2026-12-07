using BluePrinceArchipelago.Events;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Rooms;
using BluePrinceArchipelago.Utils;
using BluePrinceArchipelago.Resources;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using System.Collections.Generic;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Items
{

    /// <summary>
    ///     A series of functions for handling permanent game unlocks.
    /// </summary>
    public static class Unlocks
    {
        public static AppleOrchard AppleOrchard = new();
        public static GemstoneCaverns GemstoneCaverns = new();
        public static WestGatePath WestGatePath = new();
        public static BlackBridgeGrotto BlackBridgeGrotto = new();
        public static SatelliteDish SatelliteDish = new();
        public static Dictionary<string, PermanentUnlock> UnlockedDict = new(){
            {"Apple Orchard", AppleOrchard},
            {"Gemstone Caverns", GemstoneCaverns},
            {"West Gate Path", WestGatePath},
            {"Blackbridge Grotto", BlackBridgeGrotto},
            {"Satellite Dish", SatelliteDish}
        };
        public static Dictionary<string, PermanentUnlock> SolvedDict = new(){
            {"Orchard Gate", AppleOrchard},
            {"VAC Controls", GemstoneCaverns},
            {"West Gate", WestGatePath},
            {"Laboratory Puzzle - Blackbridge", BlackBridgeGrotto},
            {"Raise Satellite", SatelliteDish}
        };


        public static bool HasPrepatched = false;

        /// <summary>
        ///     Gets a Permanent Unlock by Name.
        /// </summary>
        /// <param name="name">The name of the unlock to find.</param>
        /// <returns>The PermanentUnlock or null if not found.</returns>
        public static PermanentUnlock GetPermanentUnlock(string name)
        {
            if (UnlockedDict.ContainsKey(name))
            {
                Logging.LogWarning(name);
                return UnlockedDict[name];
            }
            return null;
        }

        /// <summary>
        ///     Gets a Permanent Unlocks solve by it's location.
        /// </summary>
        /// <param name="locationName">The name of the location.</param>
        /// <returns></returns>
        public static PermanentUnlock GetPermanentSolveByLocation(string locationName) {
            if (SolvedDict.ContainsKey(locationName)) { 
                return SolvedDict[locationName];
            }
            return null;
        }

        /// <summary>
        ///     Try to prepatch the permanent unlocks based on gamestate.
        /// </summary>
        public static void AttemptPrePatch()
        {
            if (!HasPrepatched)
            {
                if (GemstoneCaverns.Solved && GemstoneCaverns.Unlocked && !ModInstance.GlobalPersistentManager.GetBoolVariable("Gemstone Cavern Open").Value)
                {
                    GemstoneCaverns.UnlockItem();
                    // Retroactively apply the Gemstone Cavern's Effect
                    GemstoneCaverns.ApplyEffects();
                }
                if (BlackBridgeGrotto.Solved && BlackBridgeGrotto.Unlocked && !ModInstance.GlobalPersistentManager.GetBoolVariable("Grotto Open").Value)
                {
                    BlackBridgeGrotto.UnlockItem();
                }
                if (AppleOrchard.Solved && AppleOrchard.Unlocked && !ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value)
                {
                    AppleOrchard.UnlockItem();
                    // Retroactively apply the Gemstone Cavern's Effect
                    AppleOrchard.ApplyEffects();
                }
                if (WestGatePath.Solved && WestGatePath.Unlocked && !ModInstance.GlobalPersistentManager.GetBoolVariable("West Gate Open").Value)
                {
                    WestGatePath.UnlockItem();
                }
                if (SatelliteDish.Solved && SatelliteDish.Unlocked && !ModInstance.GlobalPersistentManager.GetBoolVariable("Satellite").Value)
                {
                    SatelliteDish.UnlockItem();
                }
                HasPrepatched = true;
            }
        }
    }

    /// <summary>
    ///     A template for a Permanent Unlock.
    /// </summary>
    public abstract class PermanentUnlock
    {
        public abstract string Name { get; set; }

        public abstract string LocationName { get; set; }

        public bool Unlocked = false;
        public bool Solved = false;

        /// <summary>
        ///     Run the Unlock Code.
        /// </summary>
        public abstract void UnlockItem();

        /// <summary>
        ///     Run the Found Location Code.
        /// </summary>
        public abstract void FoundLocation();

        /// <summary>
        ///     Run the code that prevents the default behaviour.
        /// </summary>
        public abstract void PreventDefault();
    }

    public abstract class PermanentUnlockTest(string name, List<string> prerequisiteLocations) : ArchipelagoItem(name, 1)
    {
        private readonly List<string> _prerequisiteLocations = prerequisiteLocations;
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
                if (!ArchipelagoClient.LocationManager.IsLocationChecked(location))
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
        public void RegisterUnlockToUnmetPrerequisites()
        {
            foreach (string location in _prerequisiteLocations)
            {
                if (!ArchipelagoClient.LocationManager.IsLocationChecked(location))
                {
                    ArchipelagoClient.LocationManager.RegisterUnlock(this, location);
                }
            }
        }

        /// <summary>
        ///     Triggered when a prerequisite is met and the item has been unlocked. Useful for mid-run unlocks.
        /// </summary>
        public void OnPrerequisiteCompleted()
        {
            Logging.LogWarning("Prerequisite completed, re-checking", "DEBUG PERM");
            if (PrerequisitesSatisfied())
            {
                AddToWorld();
            }
        }

        /// <summary>
        ///     Run the code that prevents the default behaviour.
        /// </summary>
        public abstract void PreventDefault();

        /// <summary>
        ///     A function for simulating the effect of the unlock. Used when the unlock is received at the start of a day.
        /// </summary>
        public abstract void ApplyEffects();

        /// <summary>
        ///     Concrete Add to world behavior. Prerequisites already checked.
        /// </summary>
        public abstract void AddToWorldHook();

        public override void AddToWorld()
        {
            if (!PrerequisitesSatisfied())
            {
                Logging.LogWarning("Prerequisite un-met registering", "DEBUG PERM");
                RegisterUnlockToUnmetPrerequisites();
                PreventDefault();
                return;
            }
            AddToWorldHook();
        }
    }

    /// <summary>
    ///     The Apple Orchard PermanentUnlock.
    /// </summary>
    public class AppleOrchardTest(string name, List<string> prerequisiteLocations = null) : PermanentUnlockTest(name, prerequisiteLocations)
    {
        public override void AddToWorldHook()
        {
            PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
            appleOrchard.GetState("State 4")?.EnableActionsOfType<SendEvent>();
            PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
            appleOrchardButton.GetState("Check Code").ChangeTransition("FINISHED", "Collider's Off");

            // Log the Unlock of the Apple Orchard to Stats.
            ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Orchard_Unlocked);
            // Set the Bool in the global persistent Manager to true.
            ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = true;
            GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
        }

        public override void PreventDefault()
        {
            if (_isUnlocked) //TODO : Check if Vanilla behavior applies ?? Otherwise force open !
            {
                return; //Vanilla Behavior
            }
            ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = false;
            // Unlocks the Gate (this one seems to do it without sounds).
            PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
            PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
            appleOrchardButton.GetState("Check Code").RemoveTransition("FINISHED");
            appleOrchardButton.GetState("Check Code").AddTransition("FINISHED", "Won't Open");
            appleOrchard.GetState("State 4")?.DisableActionsOfType<SendEvent>();
            appleOrchard.GetState("State 4")?.AddAction(CustomFsmMethodManager.GetCallMethod("AppleOrchardUnlock"));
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
    ///     The Apple Orchard PermanentUnlock.
    /// </summary>
    public class AppleOrchard : PermanentUnlock
    {
        // Override the Name
        public override string Name { get; set; } = "Apple Orchard";
        public override string LocationName { get; set; } = "Orchard Gate";

        public override void UnlockItem() {
            Unlocked = true;
            PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
            appleOrchard.GetState("State 4")?.EnableActionsOfType<SendEvent>();
            PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
            appleOrchardButton.GetState("Check Code").ChangeTransition("FINISHED", "Collider's Off");
            if (Solved)
            {
                // Log the Unlock of the Apple Orchard to Stats.
                ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Orchard_Unlocked);
                // Set the Bool in the global persistent Manager to true.
                ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = true;
                GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
            }
        }
        public override void PreventDefault()
        {
            if (!Unlocked)
            {
                ModInstance.GlobalPersistentManager.GetBoolVariable("Apple Orchard Open").Value = false;
                // Unlocks the Gate (this one seems to do it without sounds).
                PlayMakerFSM appleOrchard = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/Letters Click Code (1)")?.GetComponent<PlayMakerFSM>();
                PlayMakerFSM appleOrchardButton = GameObject.Find("TERRAIN/EAST SECTOR/_CAMPSITE/CAMPSITE SOUTH CULL/Orchard Gameplay/Orchard Gate/lock anchor (1)/Rotate Anchor/Orchard Lock/Lock/Button")?.GetComponent<PlayMakerFSM>();
                appleOrchardButton.GetState("Check Code").RemoveTransition("FINISHED");
                appleOrchardButton.GetState("Check Code").AddTransition("FINISHED", "Won't Open");
                appleOrchard.GetState("State 4")?.DisableActionsOfType<SendEvent>();
                appleOrchard.GetState("State 4")?.AddAction(CustomFsmMethodManager.GetCallMethod("AppleOrchardUnlock"));
            }
        }

        public override void FoundLocation()
        {
            Solved = true;
            ModInstance.ModEventHandler.OnGateOpened(LocationName);
        }

        /// <summary>
        ///     A function for simulating the effect of the unlock. Used when the unlock is received at the start of a day.
        /// </summary>
        public void ApplyEffects() {
            ResourceManager.AdjustSteps(20);
        }

    }

    /// <summary>
    ///     The Gemstone Caverns Permanent Unlock.
    /// </summary>
    public class GemstoneCaverns : PermanentUnlock
    {
        // Override the Name
        public override string Name { get; set; } = "Gemstone Caverns";
        public override string LocationName { get; set; } = "VAC Controls";
        public GameObject RoomObject = null;

        public override void UnlockItem()
        {
            Unlocked = true;
            if (RoomObject != null)
            {
                FsmState State2 = RoomObject.transform.Find("_GAMEPLAY/Giant Switch/Giant Switch Lever").GetComponent<PlayMakerFSM>().GetState("State 2");
                State2.EnableAction(2);
                State2.RemoveLastActionOfType<CallMethod>();
            }
            if (Solved)
            {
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
        }

        public override void PreventDefault() {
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


            RoomObject = ModRoomManager.GetRoomInstance("Utility Closet");
            FsmState State2 = RoomObject.transform.Find("_GAMEPLAY/Giant Switch/Giant Switch Lever").GetComponent<PlayMakerFSM>().GetState("State 2");
            if (!Unlocked)
            {
                // This code may needs to be run after the utility closet has been spawned.
                State2.DisableAction(2);
            }
            State2.AddAction(CustomFsmMethodManager.GetCallMethod("GemstoneCavernsUnlock"));
            State2.AddAction(unfreeze);

        }

        public override void FoundLocation()
        {
            Solved = true;
            ModInstance.ModEventHandler.OnVACControlsSolved();
        }

        /// <summary>
        ///     Apply the effects of the Gemstone Caverns. For if it's unlocked during day start.
        /// </summary>
        public void ApplyEffects()
        {
            ResourceManager.AdjustGems(2);
        }
    }

    /// <summary>
    ///     The West Gate Path Permanent Unlock Object.
    /// </summary>
    public class WestGatePath : PermanentUnlock
    {
        public override string Name { get; set; } = "West Gate Path";
        public override string LocationName { get; set; } = "West Gate";

        public override void UnlockItem()
        {
            Unlocked = true;
            PlayMakerFSM GateOpened = GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened").GetComponent<PlayMakerFSM>();
            GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS OPENED");
            GateOpened.GetState("Off").ChangeTransition("click", "GATE IS OPENED");
            if (Solved)
            {
                ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.West_Path_Gate_Unlocked);

                ModInstance.GlobalPersistentManager.GetBoolVariable("West Gate Open").Value = true;

                //Run code to open gate.
                GameObject.Find("TERRAIN/WEST SECTOR/_WEST SECTOR GAMEPLAY/West Gate/Gameplay Opened")?.GetComponent<PlayMakerFSM>()?.SendEvent("Begin");
            }
        }

        public override void PreventDefault()
        {
            if (!Unlocked)
            {
                PlayMakerFSM GateOpened = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
                PlayMakerFSM GateClosed = GameObject.Find("TERRAIN").transform.Find("WEST SECTOR").Find("_WEST SECTOR GAMEPLAY").Find("West Gate").Find("Gameplay Opened").GetComponent<PlayMakerFSM>();
                FsmState GateIsClosed = GateOpened.AddState("GATE IS CLOSED");
                GateIsClosed.RemoveTransitionsTo("FINISHED");
                FsmTransition off = GateIsClosed.AddTransition("off", "Off");
                GateIsClosed.AddAction(CustomFsmMethodManager.GetCallMethod("WestGatePathUnlock"));
                GateIsClosed.AddAction(new Wait() { time = 3.3f, finishEvent = off.FsmEvent, realTime = false });
                GateOpened.GetState("Hover").ChangeTransition("click", "GATE IS CLOSED");
                GateOpened.GetState("Off").ChangeTransition("click", "GATE IS CLOSED"); 
            }

        }
        public override void FoundLocation()
        {
            ModInstance.ModEventHandler.OnGateOpened(LocationName);
            Solved = true;
        }
    }

    //TODO Confirm working and improve the handling to be more comparable to the Gemstone Caverns.

    /// <summary>
    ///     The Black Bridge Grotto Permanent Unlock Object.
    /// </summary>
    public class BlackBridgeGrotto : PermanentUnlock
    {
        public override string Name { get; set; } = "Blackbridge Grotto";
        public override string LocationName { get; set; } = "Laboratory Puzzle";

        public GameObject RoomObject = null;
        public override void UnlockItem()
        {
            Unlocked = true;
            GameObject RoomSpawnPools = GameObject.Find("__SYSTEM/Room Spawn Pools");
            for (int i = 0; i < RoomSpawnPools.transform.childCount; i++)
            {
                Transform child = RoomSpawnPools.transform.GetChild(i);
                if (child.name.Contains("Laboratory"))
                {
                    RoomObject = child.gameObject;
                    PlayMakerFSM LabMachine = RoomObject.transform.Find("_GAMEPLAY/Lab Machine").GetComponent<PlayMakerFSM>();
                    FsmState State12 = LabMachine.GetState("State 12");
                    State12.EnableAction(1);
                    State12.EnableAction(4);
                    State12.RemoveAction(7);
                }
            }
            if (Solved)
            {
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
        }

        public override void PreventDefault()
        {
            if (!Unlocked)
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
                GameObject RoomSpawnPools = GameObject.Find("__SYSTEM/Room Spawn Pools");
                for (int i = 0; i < RoomSpawnPools.transform.childCount; i++)
                {
                    Transform child = RoomSpawnPools.transform.GetChild(i);
                    if (child.name.Contains("Laboratory"))
                    {
                        RoomObject = child.gameObject;
                        PlayMakerFSM LabMachine = RoomObject.transform.Find("_GAMEPLAY/Lab Machine").GetComponent<PlayMakerFSM>();
                        FsmState State12 = LabMachine.GetState("State 12");
                        State12.DisableAction(1);
                        State12.DisableAction(4);
                        State12.InsertAction(CustomFsmMethodManager.GetCallMethod("BlackbridgeGrottoUnlock"), 4);
                        State12.AddAction(unfreeze);
                    }
                }
            }         
        }
        public override void FoundLocation()
        {
            Solved = true;
            ModInstance.ModEventHandler.OnLaboratoryPuzzleSolved();
        }
    }

    /// <summary>
    ///     The Satellite Dish Permanent Unlock Object.
    /// </summary>
    public class SatelliteDish : PermanentUnlock
    {
        public override string Name { get; set; } = "Satellite Dish";

        public override string LocationName { get; set; } = "Raise Satellite";

        public override void UnlockItem()
        {
            Unlocked = true;
            PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
            FsmState boolCheck = pt2.GetState("State 7");
            boolCheck.EnableActionsOfType<BoolTest>();
            if (Solved)
            {
                boolCheck.DisableFirstActionOfType<SendEvent>();
                ModInstance.StatsLogger.GetComponent<StatsLogger>().Record_Event(EventID.Satellite_Raised);
                GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS")?.SetActive(true);
                // Activate Satellite Dish Icon
                GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /PERMANENT ADDITIONS/5/Satellite Dish Icon")?.SetActive(true);
                GameObject.Find("TERRAIN/_GAMEPLAY (terrain)/sdish/MOVE UP B").SetActive(true);
                GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2");
                ModInstance.GlobalPersistentManager.GetBoolVariable("Satellite").Value = true;
            }  
        }

        public override void PreventDefault()
        {
            if (!Unlocked)
            {
                PlayMakerFSM pt2 = GameObject.Find("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/SUNDIAL CONTROL/pt 2").GetComponent<PlayMakerFSM>();
                FsmState boolCheck = pt2.GetState("State 7");
                boolCheck.RemoveTransitionsTo("FINISHED");
                boolCheck.DisableActionsOfType<BoolTest>();
                boolCheck.AddAction(CustomFsmMethodManager.GetCallMethod("SatelliteRaised"));
            }
        }
        public override void FoundLocation()
        {
            Solved = true;
            ModInstance.ModEventHandler.OnSatelliteRaised();
        }
    }

    /// <summary>
    ///     Blue Tents Permanent Unlock. Currently not in use.
    /// </summary>
    public class BlueTents : PermanentUnlock
    {
        public override string Name { get; set; } = "Blue Tents";
        public override string LocationName { get; set; } = "Blue Tents Pickup";

        public bool _Bought = false;

        public override void UnlockItem()
        {
            //TODO
        }

        public override void PreventDefault()
        {
            //TODO
        }
        public override void FoundLocation()
        {
        }
    }
}
