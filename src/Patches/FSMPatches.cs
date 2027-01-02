using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Rooms;
using BluePrinceArchipelago.Utils;
using BluePrinceArchipelago.Resources;
using BluePrinceArchipelago.Archipelago;
using UnityEngine;
using System.Collections.Generic;

#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif


namespace BluePrinceArchipelago.Patches
{
    /// <summary>
    ///     A series of patches applied to FSMs
    /// </summary>
    public static class FSMPatches
    {

        /// FSM Patches Naming Guidlines:
        /// Override(s) - Adjusting functionality of an FSM for mod Purposes.
        /// Patch - BugFix for a vanilla bug.
        /// Hook(s) - Adding a Hook that the mod wants to use as a trigger with minimal FSM changes.
        /// Skip - A handler for an optional adjustment that allows for skipping a vanilla mechanic or feature for speed/QoL purposes.
        /// Other - Case by Case basis, but usually just default to descriptive names.

        /// <summary>
        ///     A patch that adds the ability to force a room to appear in the next draft.
        ///     This additionally prevents the Day 1 Draft 1 forced draft.
        /// </summary>
        public static void DraftOverride()
        {
            PlayMakerFSM fsm = ModInstance.MasterPicker;
            FsmBool isDraftForced = fsm.GetBoolVariable("ForceDraft");
            FsmState ForceDraft = fsm.AddState("Force Room Draft");
            FsmState DraftForcedCheck = fsm.AddState("Draft Forced Check");
            FsmState DraftForcedSlot1 = fsm.AddState("Draft Forced Slot 1");
            FsmState DraftForcedSlot3 = fsm.AddState("Draft Forced Slot 3");
            FsmGameObject ForcedRoom = fsm.GetGameObjectVariable("ForcedRoom");
            FsmGameObject ForcedRoom2 = fsm.GetGameObjectVariable("ForcedRoom2");
            FsmGameObject ForcedRoom3 = fsm.GetGameObjectVariable("ForcedRoom3");
            DraftForcedCheck.RemoveTransitionsTo("FINISHED");
            FsmTransition Slot1 = ForceDraft.AddTransition("1", "Draft Forced Slot 1");
            FsmTransition Slot3 = ForceDraft.AddTransition("3", "Draft Forced Slot 3");
            DraftForcedCheck.AddTransition("Continue Draft", "SLOT 2");
            DraftForcedCheck.AddTransition("Force Draft", "Force Room Draft");
            FsmInt Slot = fsm.GetIntVariable("SLOT");
            DraftForcedCheck.AddLastAction(new BoolTest() { boolVariable = isDraftForced, isFalse = FsmEvent.GetFsmEvent("Continue Draft"), isTrue = FsmEvent.GetFsmEvent("Force Draft"), everyFrame = false });
            ForceDraft.AddLastAction(new IntCompare() { integer1 = Slot, integer2 = 2, lessThan = Slot1.FsmEvent, greaterThan = Slot3.FsmEvent, everyFrame = false });
            ForceDraft.AddLastAction(new SetGameObject() { everyFrame = false, gameObject = fsm.GetGameObjectVariable("RoomEngine"), variable = ForcedRoom2 });
            DraftForcedSlot1.AddLastAction(new SetGameObject() { everyFrame = false, gameObject = fsm.GetGameObjectVariable("RoomEngine"), variable = ForcedRoom });
            DraftForcedSlot3.AddLastAction(new SetGameObject() { everyFrame = false, gameObject = fsm.GetGameObjectVariable("RoomEngine"), variable = ForcedRoom3 });
            SendEvent PlanSelected = fsm.GetState("Slot 1").GetFirstActionOfType<SendEvent>();
            ForceDraft.AddLastAction(PlanSelected);
            DraftForcedSlot1.AddLastAction(PlanSelected);
            DraftForcedSlot3.AddLastAction(PlanSelected);
            ForceDraft.AddLastAction(PlanSelected);
            ForceDraft.RemoveTransitionsTo("FINISHED");
            DraftForcedSlot1.RemoveTransitionsTo("FINISHED");
            DraftForcedSlot3.RemoveTransitionsTo("FINISHED");
            FsmState DraftCodeStart = fsm.GetState("Draft Code Start");
            DraftCodeStart.ChangeTransition("FINISHED", "Draft Forced Check");
            FsmState PickAnother = fsm.GetState("Pick Another ");
            PickAnother.ChangeTransition("FINISHED", "Draft Forced Check");

            
        }

        /// <summary>
        ///     Fixes a Vanilla Bug that caused the Archives UI to show be active or inactive some of the time when it shouldn't.
        /// </summary>
        public static void DarkRoomUIPatch() 
        {
            // Darkroom Archives UI Fix
            PlayMakerFSM PlanManagement = GameObjectExtensions.FindInHierarchy("__SYSTEM/THE DRAFT/PLAN MANAGEMENT").GetComponent<PlayMakerFSM>();
            GameObject RoomsInHouse = GameObjectExtensions.FindInHierarchy("__SYSTEM/Room Lists/Rooms in House");
            FsmState DarkRoomLightsOn = PlanManagement.GetState("DarkRoom Lights On");
            ArrayListContains CheckForArchives = DarkRoomLightsOn.GetFirstActionOfType<ArrayListContains>();
            CheckForArchives.gameObject.gameObject = RoomsInHouse;
            CheckForArchives.gameObject.GameObject = RoomsInHouse;
            CheckForArchives.reference = "Rooms in House";
            FsmEvent Empty = CheckForArchives.isContainedEvent;
            CheckForArchives.isContainedEvent = CheckForArchives.isNotContainedEvent;
            CheckForArchives.isNotContainedEvent = Empty;
        }

        /// <summary>
        ///     Overrides the UpgradeDisk Pickup logic in the Global FSM so that upgrade disks function as intended.
        /// </summary>
        /// <param name="GlobalFSM">The Global FSM</param>
        public static void UpgradeDisksOverride(PlayMakerFSM GlobalFSM) {
            // Disable the Global Manager FSM states to not give this item in inventory
            FsmState state = GameItemManager.GetPickupState("Upgrade Disk");
            if (state != null)
            {
                if (GlobalFSM.GetState("State 35").Actions.Length < 3)
                {
                    // Create a boolean for tracking the current state of the 
                    FsmState ArchiveState = GlobalFSM.GetState("State 35");
                    GlobalFSM.AddGlobalTransition("Archives Upgrade Disk Pickup", "State 35");
                    FsmState TradingPostState = GlobalFSM.GetState("State 27");
                    GlobalFSM.AddGlobalTransition("Trading Post Dynamite Upgrade Disk Pickup", "State 27");
                    FsmState TombState = GlobalFSM.GetState("State 23");
                    GlobalFSM.AddGlobalTransition("Tomb Upgrade Disk Pickup", "State 22");
                    FsmState CommissaryState = GlobalFSM.GetState("State 33");
                    GlobalFSM.AddGlobalTransition("Commissary Upgrade Disk Pickup", "State 33");
                    FsmState FoundationState = GlobalFSM.GetState("State 22");
                    GlobalFSM.AddGlobalTransition("Foundation Disk Pickup", "State 22");
                    FsmState FreezerState = GlobalFSM.GetState("State 25");
                    GlobalFSM.AddGlobalTransition("Freezer Upgrade Disk Pickup", "State 22");
                    FsmState GarageState = GlobalFSM.GetState("State 30");
                    GlobalFSM.AddGlobalTransition("Garage Upgrade Disk Pickup", "State 30");
                    FsmState GreatHallState = GlobalFSM.GetState("State 29");
                    GlobalFSM.AddGlobalTransition("Great Hall Upgrade Disk Pickup", "State 29");
                    FsmState LostAndFoundState = GlobalFSM.GetState("State 28");
                    GlobalFSM.AddGlobalTransition("Lost and Found Upgrade Disk Pickup", "State 28");
                    FsmState HLCState = GlobalFSM.GetState("State 20");
                    GlobalFSM.AddGlobalTransition("Her Ladyships Chamber Upgrade Disk Pickup", "State 20");
                    FsmState MechanariumState = GlobalFSM.GetState("State 24");
                    GlobalFSM.AddGlobalTransition("Mechanarium Upgrade Disk Pickup", "State 24");
                    FsmState MorningRoomState = GlobalFSM.GetState("State 21");
                    GlobalFSM.AddGlobalTransition("Morning Room Upgrade Disk Pickup", "State 21");
                    FsmState OfficeState = GlobalFSM.GetState("State 34");
                    GlobalFSM.AddGlobalTransition("Office Upgrade Disk Pickup", "State 34");
                    FsmState VaultState = GlobalFSM.GetState("State 26");
                    GlobalFSM.AddGlobalTransition("Vault Disk Pickup", "State 26");
                    FsmState AbandonedMineState = GlobalFSM.GetState("State 31");
                    GlobalFSM.AddGlobalTransition("Abandoned Mine Pickup", "State 31");

                    FsmState roomCheck = GlobalFSM.GetState("State 19");
                    StringContains[] checks = roomCheck.GetActionsOfType<StringContains>();

                    checks[0].containsString = "adyship"; // Fix HLC check
                    checks[3].containsString = "omb"; // Fix Tomb Check
                    checks[15].falseEvent = checks[2].trueEvent; // Foundation Upgrade Disk Fix
                    state.DisableActionsOfType<SendEvent>(); //Prevents the Game from Getting Softlocked by a Freeze.
                    FsmStateAction freeze = state.GetFirstActionOfType<SendEvent>();

                    //Unfreeze 
                    SendEventByName unfreeze = new SendEventByName()
                    {
                        eventTarget = new FsmEventTarget()
                        {
                            target = FsmEventTarget.EventTarget.GameObject,
                            gameObject = new FsmOwnerDefault()
                            {
                                gameObject = GameObjectExtensions.FindInHierarchy("__SYSTEM/FPS Home/FPSController - Prince"),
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

                    GameObject[] youFoundObjects = InitializeUpgradeDiskNotifications();

                    // Add the Archive pickup Check
                    ArchiveState.InsertAction(1, freeze);
                    ArchiveState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[0], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    ArchiveState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Trading Post Pickup Check
                    TradingPostState.InsertAction(1, freeze);
                    TradingPostState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[1], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    TradingPostState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Tomb Pickup Check
                    TombState.InsertAction(1, freeze);
                    TombState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[2], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    TombState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Commissary Buy Check
                    CommissaryState.InsertAction(1, freeze);
                    CommissaryState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[3], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    CommissaryState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Foundation Pickup Check
                    FoundationState.InsertAction(1, freeze);
                    FoundationState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[4], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    FoundationState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Freezer Pickup Check
                    FreezerState.InsertAction(1, freeze);
                    FreezerState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[5], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    FreezerState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Garage Pickup Check
                    GarageState.InsertAction(1, freeze);
                    GarageState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[6], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    GarageState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Great Hall Pickup Check
                    GreatHallState.InsertAction(1, freeze);
                    GreatHallState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[7], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    GreatHallState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Lost and Found Pickup Check
                    LostAndFoundState.InsertAction(1, freeze);
                    LostAndFoundState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[8], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    LostAndFoundState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Her Ladyship's Chamber Pickup Check
                    HLCState.InsertAction(1, freeze);
                    HLCState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[9], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    HLCState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Mechanarium Pickup Check
                    MechanariumState.InsertAction(1, freeze);
                    MechanariumState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[10], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    MechanariumState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Morning Room Pickup Check
                    MorningRoomState.InsertAction(1, freeze);
                    MorningRoomState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[11], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    MorningRoomState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Office Pickup Check
                    OfficeState.InsertAction(1, freeze);
                    OfficeState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[12], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    OfficeState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Vault Pickup Check
                    VaultState.InsertAction(1, freeze);
                    VaultState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[14], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    VaultState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Add the Abandoned Mine Pickup Check
                    AbandonedMineState.InsertAction(1, freeze);
                    AbandonedMineState.InsertAction(2, new ActivateGameObject() { gameObject = new FsmOwnerDefault() { gameObject = youFoundObjects[15], ownerOption = OwnerDefaultOption.SpecifyGameObject }, activate = true, recursive = false, resetOnExit = false, everyFrame = false });
                    AbandonedMineState.InsertAction(3, unfreeze); // Backup in case the YouFound doesn't work.

                    // Remove the original Pickup actions
                    state.DisableActionsOfType<ArrayListAdd>();
                    state.DisableActionsOfType<ActivateGameObject>();
                    state.DisableActionsOfType<SendEvent>();
                    // Fix the "Finished Transition"
                    state.ChangeTransition("FINISHED", "State 19"); //Fix transitions
                    Logging.Log("Upgrade Disk Override Applied."); 
                }
                else {
                    Logging.Log("Upgrade Disk Override already applied.");
                }
                //Commissary Replacement Code
                PlayMakerFSM CommissaryMenu = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Commissary Menu")?.GetComponent<PlayMakerFSM>();
                // Prevent the Default add to inventory behavior.
                FsmState UpgradeDisksAdd = CommissaryMenu.GetState("Upgrade Disks Add");
                UpgradeDisksAdd.DisableFirstActionOfType<SetFsmInt>();
                UpgradeDisksAdd.DisableFirstActionOfType<SendEvent>();

                FsmState UpgradeDiskPurchaseState = CommissaryMenu.GetState("Upgrade Disk Purchase 2");
                UpgradeDiskPurchaseState.DisableActionsOfType<ArrayListAdd>();
                UpgradeDiskPurchaseState.DisableFirstActionOfType<ActivateGameObject>();
                UpgradeDiskPurchaseState.InsertAction(3, new SendEvent()
                {
                    eventTarget = new FsmEventTarget()
                    {
                        target = FsmEventTarget.EventTarget.GameObject,
                        gameObject = new FsmOwnerDefault()
                        {
                            gameObject = GameObject.Find("Global Manager"),
                            ownerOption = OwnerDefaultOption.SpecifyGameObject
                        },
                        fsmName = "FSM",
                        sendToChildren = false,
                        excludeSelf = false
                    },
                    sendEvent = GlobalFSM.GetGlobalTransition("Upgrade Disk Pickup").fsmEvent,
                    delay = 0f,
                    everyFrame = false
                });
                GameObject MineUpgradeSpawnGO = GameObjectExtensions.FindInHierarchy("UNDERGROUND/Candle Room/_CULLABLE - candle room/_GAMEPLAY/Mine Joint Pillar/16");
                PlayMakerFSM MineUpgradeSpawn = MineUpgradeSpawnGO.GetComponent<PlayMakerFSM>();
                if (MineUpgradeSpawn != null)
                {
                    bool found = UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_ABANDONED_MINE).Found;
                    FsmBool CanSpawnDisk = MineUpgradeSpawn.GetBoolVariable("CanSpawnDisk");
                    CanSpawnDisk.Value = found;
                    MineUpgradeSpawn.GetState("State 3").GetFirstActionOfType<BoolTest>().boolVariable = CanSpawnDisk;
                    MineUpgradeSpawn.GetState("State 3").ChangeTransition("skip", "Spawn Sanctum Key 2");
                    // Hopefully Prevent respawn on re-enter on same day.
                    MineUpgradeSpawn.GetState("Spawn Sanctum Key 2").AddAction(new SetFsmBool()
                    {
                        fsmName = "FSM",
                        gameObject = new FsmOwnerDefault()
                        {
                            gameObject = MineUpgradeSpawnGO,
                            ownerOption = OwnerDefaultOption.SpecifyGameObject,
                        },
                        variableName = "CanSpawnDisk",
                        setValue = false,
                        everyFrame = false,
                    });
                    //ArrayListContains CheckInInventory = MineUpgradeSpawn.GetState("State 4").GetFirstActionOfType<ArrayListContains>();
                    //CheckInInventory.isContainedEvent = CheckInInventory.isNotContainedEvent;
                    //FsmState CoatCheckCheck = MineUpgradeSpawn.GetState("Coat Check Check 2");
                    //CoatCheckCheck.ChangeTransition("cont", "Spawn Sanctum Key 2");
                    //if (!found)
                    //{
                    //    IntCompare KeyIntCheck = CoatCheckCheck.GetFirstActionOfType<IntCompare>();
                    //    KeyIntCheck.equal = KeyIntCheck.lessThan;
                    //}
                }
                else
                {
                    Logging.LogWarning("Error changing Abandoned Mine Upgrade disk spawn logic.");
                }
            }
        }


        /// <summary>
        ///     Internal. Initializes the notification UI objects for when Upgrade Disks are bought or purchased.
        /// </summary>
        private static GameObject[] InitializeUpgradeDiskNotifications()
        {
            //TODO : Move to FSM Patches (only user)
            GameObject YouBoughtUpgradeDisk = GameObject.Find("UI OVERLAY CAM/You Found Text/You Bought Upgrade Disk").gameObject;
            GameObject YouFoundUpgradeDisk = GameObject.Find("UI OVERLAY CAM/You Found Text/You Found Upgrade Disk").gameObject;
            GameObject ArchivesDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            ArchivesDiskNotification.SetActive(false);
            ArchivesDiskNotification.name = "You Found Upgrade Disk - Archives";

            GameObject TradingPostDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            TradingPostDiskNotification.SetActive(false);
            TradingPostDiskNotification.name = "You Found Upgrade Disk - Trading Post Dynamite";

            GameObject TombDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            TombDiskNotification.SetActive(false);
            TombDiskNotification.name = "You Found Upgrade Disk - Tomb";

            GameObject CommissaryDiskNotification = GameObject.Instantiate(YouBoughtUpgradeDisk, YouBoughtUpgradeDisk.transform.parent);
            CommissaryDiskNotification.SetActive(false);
            CommissaryDiskNotification.name = "You Bought Upgrade Disk - Commissary";

            GameObject FoundationDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            FoundationDiskNotification.SetActive(false);
            FoundationDiskNotification.name = "You Found Upgrade Disk - Foundation";

            GameObject FreezerDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            FreezerDiskNotification.SetActive(false);
            FreezerDiskNotification.name = "You Found Upgrade Disk - Freezer";

            GameObject GarageDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            GarageDiskNotification.SetActive(false);
            GarageDiskNotification.name = "You Found Upgrade Disk - Garage";

            GameObject GreatHallDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            GreatHallDiskNotification.SetActive(false);
            GreatHallDiskNotification.name = "You Found Upgrade Disk - Great Hall";

            GameObject LostAndFoundDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            LostAndFoundDiskNotification.SetActive(false);
            LostAndFoundDiskNotification.name = "You Found Upgrade Disk - Lost And Found";

            GameObject HLCDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            HLCDiskNotification.SetActive(false);
            HLCDiskNotification.name = "You Found Upgrade Disk - Her Ladyships Chamber";

            GameObject MechanariumDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            MechanariumDiskNotification.SetActive(false);
            MechanariumDiskNotification.name = "You Found Upgrade Disk - Mechanarium";

            GameObject MorningRoomDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            MorningRoomDiskNotification.SetActive(false);
            MorningRoomDiskNotification.name = "You Found Upgrade Disk - Morning Room";

            GameObject OfficeDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            OfficeDiskNotification.SetActive(false);
            OfficeDiskNotification.name = "You Found Upgrade Disk - Office";

            GameObject VaultDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            VaultDiskNotification.SetActive(false);
            VaultDiskNotification.name = "You Found Upgrade Disk - Vault";

            GameObject AbandonedMineDiskNotification = GameObject.Instantiate(YouFoundUpgradeDisk, YouFoundUpgradeDisk.transform.parent);
            AbandonedMineDiskNotification.SetActive(false);
            AbandonedMineDiskNotification.name = "You Found Upgrade Disk - Abandoned Mine";

            return [ArchivesDiskNotification, TradingPostDiskNotification, TombDiskNotification, CommissaryDiskNotification, FoundationDiskNotification, FreezerDiskNotification, GarageDiskNotification, GreatHallDiskNotification, LostAndFoundDiskNotification, HLCDiskNotification, MechanariumDiskNotification, MorningRoomDiskNotification, OfficeDiskNotification, null, VaultDiskNotification, AbandonedMineDiskNotification];
        }


        /// <summary>
        ///     Skips some of the intro cinematics because that was a big pain in testing.
        /// </summary>
        public static void IntroSkip() {
            // Menu Logo Skips
            var menuSystem = GameObject.Find("/Menu System");
            var fsm = menuSystem.GetComponent<PlayMakerFSM>();

            // Replace the transition to go to State 8 rather than Logo Slates
            fsm.Fsm.GetState("EnterMainMenu").GetTransition(0).ToFsmState = fsm.Fsm.GetState("State 8");
            fsm.Fsm.GetState("EnterMainMenu").GetTransition(1).ToFsmState = fsm.Fsm.GetState("State 8");

            // Because we skip Logo Slates we have to copy the music start action here.
            // This just replaces a fade to black that would've been removed anyway
            fsm.Fsm.GetState("State 8").actions[0] = fsm.Fsm.GetState("Logo Slates").actions[1];
            // Remove the 3 second delay
            var wait = fsm.Fsm.GetState("State 8").Actions[2].Cast<Wait>();
            wait.time = new FsmFloat(0f);
        }

        public static void MainMenuOverrides() {
            PlayMakerFSM Layout = GameObject.Find("MAIN MENU").transform.Find("MAINMENU LAYOUT").Find("Layout Setup").GetComponent<PlayMakerFSM>();
            Layout.GetState("No Save Files").DisableActionsOfType<SetPosition>();
            Layout.GetState("No Save Files").InsertAction(CustomFsmMethodManager.GetCallMethod("MainMenuLoaded"), 14);
            Layout.GetState("1 Save File Found").DisableActionsOfType<SetPosition>();
            Layout.GetState("1 Save File Found").InsertAction(CustomFsmMethodManager.GetCallMethod("MainMenuLoaded"), 17);
            Layout.GetState("2 Save File Found").DisableActionsOfType<SetPosition>();
            Layout.GetState("2 Save File Found").InsertAction(CustomFsmMethodManager.GetCallMethod("MainMenuLoaded"), 17);
            Layout.GetState("NEW GAME + PROFILE").DisableActionsOfType<SetPosition>();
            Layout.GetState("NEW GAME + PROFILE").InsertAction(CustomFsmMethodManager.GetCallMethod("MainMenuLoaded"), 17);
            Layout.GetState("Is NOT console and save IS found").DisableActionsOfType<SetPosition>();
            Layout.GetState("Is NOT console and save IS NOT found").DisableActionsOfType<SetPosition>();
        }

        /// <summary>
        ///     Adjusts the FloorPlan Pickup FSMs to function properly as location and prevent some default actions.
        /// </summary>
        public static void AddedFloorPlanOverrides()
        {
            //Planetarium
            PlayMakerFSM PlanetariumYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Planetarium Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState PlanetariumAddState = PlanetariumYesButton.GetState("State 8");
            PlanetariumAddState.DisableFirstActionOfType<SendEvent>();
            // Get the second Send Event so it can be unfrozen.
            SendEvent Unfreeze = PlanetariumAddState.GetActionsOfType<SendEvent>()[1];

            //Conservatory
            PlayMakerFSM ConservatoryYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Conservatory Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState ConservatoryAddState = ConservatoryYesButton.GetState("State 8");
            ConservatoryAddState.DisableFirstActionOfType<SendEvent>();

            //Tunnel
            PlayMakerFSM TunnelYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Tunnel Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState TunnelAddState = TunnelYesButton.GetState("State 8");
            TunnelAddState.DisableActionsOfType<SetFsmBool>();

            //Throne Room
            PlayMakerFSM ThroneRoomYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Throne Room Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState ThroneRoomAddState = ThroneRoomYesButton.GetState("Tomorrow");
            ThroneRoomAddState.DisableFirstActionOfType<ActivateGameObject>();
            ThroneRoomAddState.GetFirstActionOfType<SetFsmBool>().variableName = "Throne Room Added";
            // Throne Room normally calls a popup that unfreezes the player movement, however we don't want that to display so we deactivate it
            ThroneRoomAddState.AddAction(Unfreeze);

            //Treasure Trove
            PlayMakerFSM TreasureTroveYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Treasure Trove Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState TreasureTroveAddState = TreasureTroveYesButton.GetState("State 8");
            TreasureTroveAddState.DisableFirstActionOfType<SendEvent>();
            //Deep copy the Tunnel CallMethod, Treasure Trove doesn't disappear on sending the event nor day to day
            FsmState TunnelPickupEvent = new FsmState(TunnelYesButton.GetState("State 7"));
            TunnelPickupEvent.LoadActions();
            CallMethod TreasureTrovePickup = TunnelPickupEvent.GetFirstActionOfType<CallMethod>();
            TreasureTrovePickup.parameters[0].SetValue(EnumExtensions.EnumToIl2Cpp<EventID>("Treasure_Trove_Floorplan_Found"));
            TreasureTroveYesButton.GetState("State 7").AddFirstAction(TreasureTrovePickup);

            //Mechanarium
            PlayMakerFSM MechanariumYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/MECHANARIUM Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState MechanariumAddState = MechanariumYesButton.GetState("State 8");
            MechanariumAddState.DisableFirstActionOfType<SendEvent>();

            //Lost & Found
            PlayMakerFSM LostandFoundYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Lost&Found Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState LostandFoundAddState = LostandFoundYesButton.GetState("State 8");
            LostandFoundAddState.DisableFirstActionOfType<SendEvent>();


            //Closed Exhibit
            PlayMakerFSM ClosedExhibitYesButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/DOCUMENTS/RED LETTER STUDY - doc/Page 3/Closed Exhibit Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState ClosedExhibitAddState = ClosedExhibitYesButton.GetState("State 8");
            ClosedExhibitAddState.DisableFirstActionOfType<SendEvent>();

            //Drafting Studio Adds

            //Clock Tower
            PlayMakerFSM ClockTowerDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/CLOCK TOWER/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState ClockTowerAddState = ClockTowerDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            //The Kennel
            PlayMakerFSM TheKennelDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/THE KENNEL/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState TheKennelAddState = TheKennelDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            //Vestibule
            PlayMakerFSM VestibuleDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/VESTIBULE/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState VestibuleAddState = VestibuleDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            //Dovecote
            PlayMakerFSM DovecoteDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/DOVECOTE/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState DovecoteAddState = DovecoteDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            //Solarium
            PlayMakerFSM SolariumDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/SOLARIUM/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState SolariumAddState = SolariumDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            // Dormitory
            PlayMakerFSM DormitoryDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/DORMITORY/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState DormitoryAddState = DormitoryDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            // Casino
            PlayMakerFSM CasinoDraftButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Drafting Studio UI/CASINO/DRAFT BUTTON").GetComponent<PlayMakerFSM>();
            FsmState CasinoAddState = CasinoDraftButton.GetState("Add this Floorplan to your DRAFT POOL");

            // Prevents the CoM from erronously granting the planetarium location.
            PlayMakerFSM CoMAddButton = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/UI Documents/MINI MENUS/Duplicate Find - menu/2 Button Spread (2)/YES BUTTON").GetComponent<PlayMakerFSM>();
            FsmState CoMEventState = CoMAddButton.GetState("State 7");
            CoMEventState.DisableFirstActionOfType<CallMethod>();

            //Plan Picker
            PlayMakerFSM PlanPicker = ModInstance.PlanPicker.GetComponent<PlayMakerFSM>();
            PlanPicker.GetState("Dormitory Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Clock Tower Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Dovecote Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Solarium Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("The Kennel Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Vestibule Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Planetarium").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Tunnel").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Treasure Trove Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Lost & Found Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Conservatory Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Closed Exhibit Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Mechanarium Add").DisableActionsOfType<ArrayListAdd>();
            PlanPicker.GetState("Casino Add").DisableActionsOfType<ArrayListAdd>();
        }

        public static void TradingPostOverrides() {
            PlayMakerFSM TradingPostMenu = GameObject
                .Find("UI OVERLAY CAM")
                .transform.Find("Trading Post Menu")
                .Find("Items PM bridge").gameObject
                .GetComponent<PlayMakerFSM>();

            FsmState MenuIconUpdate = TradingPostMenu.GetState("Menu Icon Update");
            MenuIconUpdate.AddAction(CustomFsmMethodManager.GetCallMethod("ItemTraded"));
            MenuIconUpdate.ChangeTransition("FINISHED", "TEXT ALERT - TRADE ACCEPTED!");
        }

        /// <summary>
        ///     Overrides the Default Outer Draft Algorithm.
        /// </summary>
        public static void OuterDraftOverrides()    
        {
            PlayMakerFSM MasterPicker = ModInstance.MasterPicker;

            // Prevent the Patch from being applied more than once.
            if (MasterPicker.GetState("Pick Outer Slot") == null)
            {
                // Prevent Default Draft Code Calls.
                FsmInt RerollCount = MasterPicker.GetIntVariable("Reroll Count");
                RerollCount.Value = 0;
                PlayMakerFSM StandaloneDoorCode = GameObjectExtensions.FindInHierarchy("Standalone Rooms/Rustic Door/Rustic Door/Standalone Door Code").GetComponent<PlayMakerFSM>();
                FsmState SendFreeze = StandaloneDoorCode.GetState("Send Freeze");
                FsmState ShuffleRooms = StandaloneDoorCode.AddState("Shuffle Rooms");
                SendFreeze.DisableAction(5);
                //SendFreeze.DisableAction(7);
                //RegisteredFSMEvent OuterDraftStart = FSMEventHandler.RegisteredEvents["Outer Draft Start"];
                CallMethod OuterDraftReroll = CustomFsmMethodManager.GetCallMethod("OuterDraftReroll");

                //ShuffleRooms.AddAction(OuterDraftStart.Event);
                //ShuffleRooms.RemoveTransitionsTo("FINISHED");
                //SendFreeze.ChangeTransition("FINISHED", "Shuffle Rooms");
                StandaloneDoorCode.AddGlobalTransition("ResumeDraft", "State 1");
                FsmState BerryCheck = MasterPicker.GetState("Berry Check");
                FsmState OuterSlotPick = MasterPicker.GetState("Outer slot pick");
                BerryCheck.ChangeTransition("FINISHED", "Outer slot pick");
                GameObject Closet = ModRoomManager.GetRoomByName("CLOSET").GameObj;
                FsmGameObject OuterRoom1 = MasterPicker.AddFsmGameObject("OuterRoom1", Closet);
                FsmGameObject OuterRoom2 = MasterPicker.AddFsmGameObject("OuterRoom2", Closet);
                FsmGameObject OuterRoom3 = MasterPicker.AddFsmGameObject("OuterRoom3", Closet);

                // Prevent the Default Room Picking.
                OuterSlotPick.DisableFirstActionOfType<CallMethod>();
                OuterSlotPick.DisableFirstActionOfType<SendEvent>();

                // Add a New state that can be looped back to.
                FsmState PickOuterSlot = MasterPicker.AddState("Pick Outer Slot");
                OuterSlotPick.AddTransition("FINISHED", "Pick Outer Slot");

                // Add a transition to be used Later.
                MasterPicker.AddGlobalTransition("Outer Redraft", "Outer slot pick");

                FsmState OuterSlot1 = MasterPicker.AddState("Outer Slot 1");
                FsmState OuterSlot3 = MasterPicker.AddState("Outer Slot 3");
                PickOuterSlot.AddTransition("Slot1", "Outer Slot 1");
                PickOuterSlot.AddTransition("Slot3", "Outer Slot 3");

                // Build the PickOuterSlot State.
                SendEvent PlanSelected = MasterPicker.GetState("Slot 1").GetFirstActionOfType<SendEvent>();
                IntCompare CheckSlot = new IntCompare() { integer1 = MasterPicker.GetIntVariable("SLOT"), integer2 = 2, lessThan = FsmEvent.GetFsmEvent("Slot1"), greaterThan = FsmEvent.GetFsmEvent("Slot3") };
                PickOuterSlot.AddAction(CheckSlot);
                PickOuterSlot.AddAction(new SetGameObject()
                {
                    everyFrame = false,
                    gameObject = OuterRoom2,
                    variable = MasterPicker.FindGameObjectVariable("RoomEngine")
                });
                PickOuterSlot.AddAction(PlanSelected);
                PickOuterSlot.RemoveTransitionsTo("FINISHED");

                // Build the OuterSlot1 State.
                OuterSlot1.AddAction(new SetGameObject()
                {
                    everyFrame = false,
                    gameObject = OuterRoom1,
                    variable = MasterPicker.FindGameObjectVariable("RoomEngine")
                });
                OuterSlot1.AddAction(PlanSelected);
                OuterSlot1.RemoveTransitionsTo("FINISHED");

                // Build the OuterSlot3 State.
                OuterSlot3.AddAction(new SetGameObject()
                {
                    everyFrame = false,
                    gameObject = OuterRoom3,
                    variable = MasterPicker.FindGameObjectVariable("RoomEngine")
                });
                OuterSlot3.AddAction(PlanSelected);
                OuterSlot3.RemoveTransitionsTo("FINISHED");

                // Change the Monk path to fall back on the PickOuterSlot if it isn't a Monk Pick.
                FsmState OuterSlotPick2 = MasterPicker.GetState("Outer slot pick 2");
                OuterSlotPick2.ChangeTransition("3", "Pick Outer Slot");

                FsmState StandaloneRedraw = MasterPicker.GetState("Standalone Redraw");
                IntAdd AddToRedraw = new IntAdd() { intVariable = RerollCount, add = 1, everyFrame = false };
                StandaloneRedraw.AddAction(AddToRedraw);
                StandaloneRedraw.AddAction(OuterDraftReroll);
                StandaloneRedraw.RemoveTransitionsTo("FINISHED");

                StandaloneDoorCode.GetState("State 5").DisableAction(3);
            }
        }

        public static void StaticLocationHooks()
        {   
            //Sundial Hooks:
            GameObject Step1 = GameObjectExtensions.FindInHierarchy("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/STEP 1");
            GameObject Step2 = GameObjectExtensions.FindInHierarchy("TERRAIN/EAST SECTOR/_APPLE ORCHARD/Back Orchard (cull)/BAKE LAYERS/Water - Just cast/STEP 2");
            for (int i = 0; i < 8; i++)
            {
                GameObject child1 = Step1.transform.GetChild(i).gameObject;
                GameObject child2 = Step2.transform.GetChild(i).gameObject;
                child1.GetComponent<PlayMakerFSM>().GetState("State 9").AddAction(CustomFsmMethodManager.GetCallMethod("SundialScorched"));
                child2.GetComponent<PlayMakerFSM>().GetState("State 9").AddAction(CustomFsmMethodManager.GetCallMethod("SundialScorched"));
            }

            //Entrance Hall Vase Hooks
            PlayMakerFSM Vase1 = GameObjectExtensions.FindInHierarchy("ROOMS/Entrance Hall/_GAMEPLAY/VASES/Vase 1").GetComponent<PlayMakerFSM>();
            Vase1.GetState("BREAK!").AddAction(CustomFsmMethodManager.GetCallMethod("EntranceHallVaseBrokenEast"));
            PlayMakerFSM Vase2 = GameObjectExtensions.FindInHierarchy("ROOMS/Entrance Hall/_GAMEPLAY/VASES/Vase 2").GetComponent<PlayMakerFSM>();
            Vase2.GetState("BREAK!").AddAction(CustomFsmMethodManager.GetCallMethod("EntranceHallVaseBrokenWest"));

            //Entrance Hall Allowance Envelope Hooks
            GameObject AllowanceEnvelope = GameObjectExtensions.FindInHierarchy("ROOMS/Entrance Hall/_GAMEPLAY/Allowance Envelope");
            AllowanceEnvelope.GetComponent<PlayMakerFSM>().GetState("State 2").AddAction(CustomFsmMethodManager.GetCallMethod("AllowanceEnvelopePickedUp"));

            //Room directory
            PlayMakerFSM tilehHover4Fsm = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/ROOM INFO").GetComponent<PlayMakerFSM>();
            FsmState clickState = tilehHover4Fsm.GetState("Info On");
            clickState.AddAction(CustomFsmMethodManager.GetCallMethod("AddTrackerUI"));

            //Room Change
            PlayMakerFSM hudText = GameObject.Find("__SYSTEM/HUD/Room Text").GetComponent<PlayMakerFSM>();
            FsmState textChangeState = hudText.GetState("State 1");
            textChangeState.AddAction(CustomFsmMethodManager.DeferInvocation(LogRoomName, "TextUpdate"));

            //Chess hooks
            ChessBoardHooks();
            ChessPiecesHooks();
        }

        public static void ChessBoardHooks()
        {
            PlayMakerFSM chessFSM = GameObject.Find("UNDERGROUND/Candle Room/_CULLABLE - candle room/_STATIC/cullabe - PRECiPICE/Chess Room/_GAMEPLAY/ChessGameManager/CHESS FSM").GetComponent<PlayMakerFSM>();
            Dictionary<string, string> chessPieceStateName = new()
            {
                {"Pawn", "Good Square"},
                {"Knight", "Good Square 2"},
                {"Bishop", "Good Square 4"},
                {"King", "Good Square 5"},
                {"Rook", "Good Square 6"},
                {"Queen", "Good Square 7"},
            }; 
            foreach (KeyValuePair<string, string> kvp in chessPieceStateName)
            {
                string chessPieceName = kvp.Key;
                string stateName = kvp.Value;
                chessFSM.GetState(stateName).AddAction(CustomFsmMethodManager.DeferInvocation(() => { OnChessPieceCorrectlyPlaced(chessPieceName); }, $"{chessPieceName}Placement"));
            }
            FsmState winState = chessFSM.GetState("Win - Open the Pieces Animation");
            winState.AddAction(CustomFsmMethodManager.DeferInvocation(LogChessWin, "ChessWin"));
        }

        public static void ChessPiecesHooks()
        {
            string castlingState = "Animate Chess Objects 2";
            string castleCallMethodName = "CastleHook";
            PlayMakerFSM rookFSM = GameObject.Find("UNDERGROUND/Candle Room/_CULLABLE - candle room/_STATIC/cullabe - PRECiPICE/Chess Room/Big Pieces/Big Rook").GetComponent<PlayMakerFSM>();
            FsmState rookCastlingState = rookFSM.GetState(castlingState);
            rookCastlingState.AddAction(CustomFsmMethodManager.DeferInvocation(LogCastle, castleCallMethodName));
            PlayMakerFSM kingFSM = GameObject.Find("UNDERGROUND/Candle Room/_CULLABLE - candle room/_STATIC/cullabe - PRECiPICE/Chess Room/Big Pieces/Big King").GetComponent<PlayMakerFSM>();
            FsmState kingCastlingState = kingFSM.GetState(castlingState);
            kingCastlingState.AddAction(CustomFsmMethodManager.GetCallMethod(castleCallMethodName));
        }

        //TODO: REMOVE
        public static void LogRoomName()
        {
            Logging.LogWarning("Text Updated from state 1", "DEBUG");
            Logging.LogWarning(Algorithm.GetCurrentRoomName(), "DEBUG");
        }

        //TODO: Hook properly
        public static void OnChessPieceCorrectlyPlaced(string chessPieceName)
        {
            Logging.LogWarning($"Chess piece {chessPieceName} placed on a good square", "DEBUG");
            ArchipelagoClient.LocationManager.CheckLocation($"{chessPieceName.ToTitleCase()} placed");
        }

        //TODO: Hook properly
        public static void LogChessWin()
        {
            Logging.LogWarning("Board Solved!", "DEBUG");
        }

        //TODO: Hook properly
        public static void LogCastle()
        {
            Logging.LogWarning("Castled!", "DEBUG");
        }


        public static void AllowanceEnvelopeSpawnFix() {
            PlayMakerFSM Day = GameObject.Find("DAY").GetComponent<PlayMakerFSM>();
            Day.GetState("Allowance").DisableFirstActionOfType<IntCompare>();
        }

        public static void ZeroStepEndingHook()
        {
            PlayMakerFSM ZeroStepEnding = GameObject.Find("UI OVERLAY CAM").GetChild("ZERO STEP ENDING").GetComponent<PlayMakerFSM>();
            ZeroStepEnding.GetState("State 3").AddAction(CustomFsmMethodManager.GetCallMethod("ZeroStepEnding"));
        }

        public static void PickerOverrides()
        {
            ModInstance.MasterPicker.GetBoolVariable("TunnelUnlocked");
            ModInstance.MasterPicker.GetBoolVariable("GarageUnlocked");
            ModInstance.MasterPicker.GetBoolVariable("SecretPassageUnlocked");
            ModInstance.MasterPicker.GetBoolVariable("FoundationUnlocked");

            FsmOwnerDefault MasterPickerFOD = new FsmOwnerDefault()
            {
                gameObject = new FsmGameObject() {
                    value = GameObjectExtensions.FindInHierarchy("__SYSTEM/THE DRAFT/PLAN PICKER/MASTER PICKER - OVERRIDE")
                },
                GameObject = new FsmGameObject()
                {
                    Value = GameObjectExtensions.FindInHierarchy("__SYSTEM/THE DRAFT/PLAN PICKER/MASTER PICKER - OVERRIDE")
                },
                ownerOption = OwnerDefaultOption.SpecifyGameObject
            };

            //Front - Tier 1
            PlayMakerFSM FrontTier1 = ModInstance.PlanPicker.transform.Find("FRONT - Tier 1").gameObject.GetComponent<PlayMakerFSM>();
            FrontTier1.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //FrontBack - Rare
            PlayMakerFSM FrontBackRare = ModInstance.PlanPicker.transform.Find("FRONTBACK - RARE").gameObject.GetComponent<PlayMakerFSM>();
            FrontBackRare.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //South Pierce
            PlayMakerFSM SouthPierce = ModInstance.PlanPicker.transform.Find("SOUTH PIERCE").gameObject.GetComponent<PlayMakerFSM>();
            SouthPierce.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //North Pierce
            PlayMakerFSM NorthPierce = ModInstance.PlanPicker.transform.Find("NORTH PIERCE").gameObject.GetComponent<PlayMakerFSM>();
            NorthPierce.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Corner Tier 1
            PlayMakerFSM CornerTier1 = ModInstance.PlanPicker.transform.Find("CORNER - Tier 1").gameObject.GetComponent<PlayMakerFSM>();
            CornerTier1.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Corner Rare
            PlayMakerFSM CornerRare = ModInstance.PlanPicker.transform.Find("CORNER - RARE").GetComponent<PlayMakerFSM>();
            CornerRare.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Center Tier 1
            PlayMakerFSM CenterTier1 = ModInstance.PlanPicker.transform.Find("CENTER - Tier 1").gameObject.GetComponent<PlayMakerFSM>();
            
            //  Tunnel Check
            GetFsmBool CT1TunnelCheck = CenterTier1.GetState("TUNNEL CHECK").GetAction<GetFsmBool>(0);
            CT1TunnelCheck.gameObject = MasterPickerFOD;
            CT1TunnelCheck.variableName = "TunnelUnlocked";
            CenterTier1.GetState("TUNNEL CHECK").GetAction<BoolTest>(1).isFalse = CenterTier1.GetTransition("TUNNEL CHECK", "0").fsmEvent;

            //  Foundation Check
            FsmBool CT1Bool = CenterTier1.GetBoolVariable("FoundationUnlocked");
            CT1Bool.Value = true;
            CenterTier1.GetState("Foundation Removal").InsertAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                variableName = "FoundationUnlocked",
                storeValue = CT1Bool,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
                fsmName = "FSM"
            }, 4);
            CenterTier1.GetState("Foundation Removal").InsertAction(new BoolTest()
            {
                boolVariable = CT1Bool,
                isFalse = CenterTier1.GetTransition("Foundation Removal", "0").fsmEvent,
                everyFrame = false
            }, 5);
            CenterTier1.GetState("Check").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Center Tier 2
            PlayMakerFSM CenterTier2 = ModInstance.PlanPicker.transform.Find("CENTER - Tier 2").gameObject.GetComponent<PlayMakerFSM>();
            
            //  Tunnel Check
            GetFsmBool CT2TunnelCheck = CenterTier2.GetState("TUNNEL CHECK 2").GetAction<GetFsmBool>(0);
            CT2TunnelCheck.gameObject = MasterPickerFOD;
            CT2TunnelCheck.variableName = "TunnelUnlocked";
            CenterTier2.GetState("TUNNEL CHECK 2").GetAction<BoolTest>(1).isFalse = CenterTier2.GetTransition("TUNNEL CHECK 2", "0").fsmEvent;

            //  Foundation Check
            FsmBool CT2Bool = CenterTier2.GetBoolVariable("FoundationUnlocked");
            CT2Bool.Value = true;

            CenterTier2.GetState("Foundation Removal").InsertAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                variableName = "FoundationUnlocked",
                storeValue = CT2Bool,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
                fsmName = "FSM"
            }, 4);
            CenterTier2.GetState("Foundation Removal").InsertAction(new BoolTest()
            {
                boolVariable = CT2Bool,
                isFalse = CenterTier1.GetTransition("Foundation Removal", "0").fsmEvent,
                everyFrame = false
            }, 5);
            CenterTier2.GetState("Check 4").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Center Tier 3
            PlayMakerFSM CenterTier3 = ModInstance.PlanPicker.transform.Find("CENTER - Tier 3").gameObject.GetComponent<PlayMakerFSM>();
           
            //  Tunnel Check
            GetFsmBool CT3TunnelCheck = CenterTier2.GetState("TUNNEL CHECK 2").GetAction<GetFsmBool>(0);
            CT3TunnelCheck.gameObject = MasterPickerFOD;
            CT3TunnelCheck.variableName = "TunnelUnlocked";
            CenterTier2.GetState("TUNNEL CHECK 2").GetAction<BoolTest>(1).isFalse = CenterTier2.GetTransition("TUNNEL CHECK 2", "0").fsmEvent;

            //  Foundation Check
            FsmBool CT3Bool = CenterTier3.GetBoolVariable("FoundationUnlocked");
            CT3Bool.Value = true;
            CenterTier3.GetState("Foundation Removal").InsertAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                variableName = "FoundationUnlocked",
                storeValue = CT3Bool,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
                fsmName = "FSM"
            }, 4);
            CenterTier3.GetState("Foundation Removal").InsertAction(new BoolTest()
            {
                boolVariable = CT3Bool,
                isFalse = CenterTier1.GetTransition("Foundation Removal", "0").fsmEvent,
                everyFrame = false
            }, 5);
            CenterTier3.GetState("Check 4").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Edge Advance Eastwing - G
            PlayMakerFSM EdgeAdvanceEast = ModInstance.PlanPicker.transform.Find("EDGE ADVANCE EASTWING - G").gameObject.GetComponent<PlayMakerFSM>();
           
            //  Secret Passage Check
            FsmBool EAESecretPassageUnlocked = EdgeAdvanceEast.GetBoolVariable("SecretPassageUnlocked");
            EdgeAdvanceEast.GetState("Rank Check fo SP").AddAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                fsmName = "FSM",
                variableName = "SecretPassageUnlocked",
                storeValue = EAESecretPassageUnlocked,
                everyFrame = false
            });
            EdgeAdvanceEast.GetState("Rank Check fo SP").AddAction(new BoolTest()
            {
                boolVariable = EAESecretPassageUnlocked,
                isTrue = EdgeAdvanceEast.GetState("Rank Check fo SP").GetAction<IntCompare>(3).greaterThan,
                everyFrame = false
            });
            EdgeAdvanceEast.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            //Edge Advance Westwing - G
            PlayMakerFSM EdgeAdvanceWest = ModInstance.PlanPicker.transform.Find("EDGE ADVANCE WESTWING - G").gameObject.GetComponent<PlayMakerFSM>();
            
            //  Secret Passage Check
            FsmBool EAWSecretPassageUnlocked = EdgeAdvanceWest.GetBoolVariable("SecretPassageUnlocked");
            EdgeAdvanceWest.GetState("Rank Check fo SP 2").AddAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                fsmName = "FSM",
                variableName = "SecretPassageUnlocked",
                storeValue = EAWSecretPassageUnlocked,
                everyFrame = false,
                fsm = ModInstance.MasterPicker
            });
            EdgeAdvanceWest.GetState("Rank Check fo SP 2").AddAction(new BoolTest()
            {
                boolVariable = EAWSecretPassageUnlocked,
                isTrue = EdgeAdvanceWest.GetState("Rank Check fo SP 2").GetAction<IntCompare>(3).greaterThan,
                everyFrame = false
            });

            //  Garage Check
            FsmBool EAWGarageUnlocked = EdgeAdvanceWest.GetBoolVariable("GarageUnlocked");
            
            EdgeAdvanceWest.GetState("Rank Check (for garage)").InsertAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                fsmName = "FSM",
                variableName = "GarageUnlocked",
                storeValue = EAWGarageUnlocked,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
            }, 0);
            EdgeAdvanceWest.GetState("Rank Check (for garage)").InsertAction(new BoolTest()
            {
                boolVariable = EAWGarageUnlocked,
                isFalse = EdgeAdvanceWest.GetTransition("Rank Check (for garage)", "no").fsmEvent,
                everyFrame = false
            }, 1);
            EdgeAdvanceWest.GetState("Set Arrays").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            // Edge Retreat Eastwing - G
            PlayMakerFSM EdgeRetreatEast = ModInstance.PlanPicker.transform.Find("EDGE RETREAT EASTTWING -  G").gameObject.GetComponent<PlayMakerFSM>();
            
            // Secret Passsage Check
            FsmBool ERESecretPassageUnlocked = EdgeRetreatEast.GetBoolVariable("SecretPassageUnlocked");
            EdgeRetreatEast.GetState("Rank Check fo SP").AddAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                fsmName = "FSM",
                variableName = "SecretPassageUnlocked",
                storeValue = ERESecretPassageUnlocked,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
            });
            EdgeRetreatEast.GetState("Rank Check fo SP").AddAction(new BoolTest()
            {
                boolVariable = ERESecretPassageUnlocked,
                isTrue = EdgeRetreatEast.GetState("Rank Check fo SP").GetAction<IntCompare>(2).greaterThan,
                everyFrame = false
            });
            EdgeRetreatEast.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

             // Edge Retreat Westwing - G
            PlayMakerFSM EdgeRetreatWest = ModInstance.PlanPicker.transform.Find("EDGE RETREAT WESTWING -  G").gameObject.GetComponent<PlayMakerFSM>();
            
            // Secret Passsage Check
            FsmBool ERWSecretPassageUnlocked = EdgeRetreatWest.GetBoolVariable("SecretPassageUnlocked");
            EdgeRetreatWest.GetState("Rank Check fo SP").AddAction(new GetFsmBool()
            {
                gameObject = MasterPickerFOD,
                fsmName = "FSM",
                variableName = "SecretPassageUnlocked",
                storeValue = ERWSecretPassageUnlocked,
                everyFrame = false,
                fsm = ModInstance.MasterPicker,
            });
            EdgeRetreatWest.GetState("Rank Check fo SP").AddAction(new BoolTest()
            {
                boolVariable = ERWSecretPassageUnlocked,
                isTrue = EdgeRetreatWest.GetState("Rank Check fo SP").GetAction<IntCompare>(2).greaterThan,
                everyFrame = false
            });
            EdgeRetreatWest.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            // Edge Pierce East
            PlayMakerFSM EdgePierceEast = ModInstance.PlanPicker.transform.Find("EDGEPIERCE EAST").gameObject.GetComponent<PlayMakerFSM>();
            EdgePierceEast.GetState("State 2").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);

            // Edge Pierce West
            PlayMakerFSM EdgePierceWest = ModInstance.PlanPicker.transform.Find("EDGEPIERCE WEST").gameObject.GetComponent<PlayMakerFSM>();
            EdgePierceWest.GetState("Set Arrays").InsertAction(CustomFsmMethodManager.GetCallMethod("BeforeDraftStart"), 0);
        }

        public static void StepManagerOverride()
        {
            // UpdateSteps Event
            OverrideResourceEvent("Running Shoes check", ModInstance.StepManager, "State 5", StepResourceManager.GetUpdateStepMethod);
            OverrideResourceEvent("Running Shoes check 2", ModInstance.StepManager, "State 1", StepResourceManager.GetUpdateStepMethod);

            // Update Event
            OverrideResourceEvent("STEP LOCK", ModInstance.StepManager, "State 5", StepResourceManager.GetUpdateMethod);
            OverrideResourceEvent("STEP LOCK 2", ModInstance.StepManager, "State 1", StepResourceManager.GetUpdateMethod);

            // Event 0
            OverrideResourceEvent("State 2", ModInstance.StepManager, "State 1", StepResourceManager.GetEvent0);

            // Event 10
            OverrideResourceEvent("State 3", ModInstance.StepManager, "State 1", StepResourceManager.GetEvent10);
        }

        public static void DiceManagerOverride() {

            // Update
            OverrideResourceEvent("State 4", ModInstance.DiceManager, "State 1", DiceResourceManager.GetUpdateMethod);
            OverrideResourceEvent("State 5", ModInstance.DiceManager, "State 1", DiceResourceManager.GetUpdateMethod);
            OverrideResourceEvent("State 6", ModInstance.DiceManager, "State 1", DiceResourceManager.GetUpdateMethod);
            OverrideResourceEvent("State 8", ModInstance.DiceManager, "State 1", DiceResourceManager.GetUpdateMethod);
        }

        public static void GemManagerOverride() {

            // Update
            OverrideResourceEvent("The Initial Graphics Turn On", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdateMethod);
            OverrideResourceEvent("State 2", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdateMethod, false);

            // Update 2
            OverrideResourceEvent("The Initial Graphics Turn On 2", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdate2Method);
            OverrideResourceEvent("Not Enough Gems", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdate2Method);

            // Freeze
            OverrideResourceEvent("State 9", ModInstance.GemManager, "State 1", GemResourceManager.GetFreezeMethod, false);
            OverrideResourceEvent("Quickfreeze", ModInstance.GemManager, "State 1", GemResourceManager.GetFreezeMethod, false);

            // Unfreeze
            OverrideResourceEvent("State 4", ModInstance.GemManager, "State 1", GemResourceManager.GetUnFreezeMethod);

            OverrideResourceEvent("State 20", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdateWithSoundMethod);
            OverrideResourceEvent("State 19", ModInstance.GemManager, "State 1", GemResourceManager.GetUpdateWithSoundMethod);
        }

        public static void GoldManagerOverride()
        {

            // Update
            OverrideResourceEvent("Initial Graphics Turn On", ModInstance.GoldManager, "State 1", GoldResourceManager.GetUpdateMethod);
            OverrideResourceEvent("Is spending gold?", ModInstance.GoldManager, "State 1", GoldResourceManager.GetUpdateMethod);

            // Update 2
            OverrideResourceEvent("Initial Graphics Turn On 2", ModInstance.GoldManager, "State 1", GoldResourceManager.GetUpdate2Method);
            OverrideResourceEvent("Is spending gold?", ModInstance.GoldManager, "State 1", GoldResourceManager.GetUpdate2Method);

            // Freeze
            OverrideResourceEvent("State 3", ModInstance.GoldManager, "State 1", GoldResourceManager.GetFreezeMethod, false);

            // UnFreeze
            OverrideResourceEvent("State 4", ModInstance.GoldManager, "State 1", GoldResourceManager.GetUnFreezeMethod);
        }

        public static void KeyManagerOverride()
        {
            // Update
            OverrideResourceEvent("Initial Graphics Turn On", ModInstance.KeyManager, "State 1", KeyResourceManager.GetUpdateMethod);
            OverrideResourceEvent("State 2", ModInstance.KeyManager, "State 1", KeyResourceManager.GetUpdateMethod);

            // UpdateWithSound
            OverrideResourceEvent("Sound", ModInstance.KeyManager, "State 1", KeyResourceManager.GetUpdateWithSoundMethod);
            OverrideResourceEvent("Sound 2", ModInstance.KeyManager, "State 1", KeyResourceManager.GetUpdateWithSoundMethod);
        }

        /// <summary>
        ///     A helper method for more quickly overriding the FSMs related to 
        /// </summary>
        /// <param name="statename">The state name of the FSM that will invoke our function.</param>
        /// <param name="fsm">The PlayMakerFSM of the appropriate resource manager.</param>
        /// <param name="toState">The name of the state to transition to when done.</param>
        /// <param name="action">The CallMethod action to invoke.</param>
        /// <param name="changeTransition">If the "FINISHED" transition should be hooked to the toState.</param>
        private static void OverrideResourceEvent(string statename, PlayMakerFSM fsm, string toState, FsmStateAction action, bool changeTransition = true) {
            FsmState state = fsm.GetState(statename);
            state.RemoveAllActions();
            if (changeTransition)
            {
                state.ChangeTransition("FINISHED", toState);
            }
           
            state.AddAction(action);
        }

        /// <summary>
        ///     Adjusts the Video Cam FSM responsible for triggering Alzara cinematics.
        /// </summary>
        public static void AlzaraOverride()
        {
            PlayMakerFSM videoCam = GameObject.Find("VIDEO CAM").GetComponent<PlayMakerFSM>();

            string[] alzaraClips = ["First Fortune", "2nd Fortune", "Third Fortune", "Fourth Fortune", "Fifth Fortune", "Sixth Fortune"];
            for (int clipNum = 0; clipNum < 6; clipNum++)
            {
                videoCam.GetState(alzaraClips[clipNum]).DisableActionsOfType<IntAdd>();
                videoCam.GetState(alzaraClips[clipNum]).GetFirstActionOfType<CallMethod>().parameters[0].SetValue(EnumExtensions.EnumToIl2Cpp<EventID>($"Alzara_{clipNum+1}"));
            } 
        }

        /// <summary>
        ///     Adjusts the tunnel area and the precipice wall FSMs to call the same event as the cliff planks.
        /// </summary>
        public static void WallOverride()
        {
            PlayMakerFSM tunnelWall = GameObject.Find("TERRAIN/SOUTH SECTOR/_CLIFF AREA/_CLIFF TO CULL/DRIVE TUNNEL/BAKE LAYERS/L16  cast recieve/DRIVE TUNNEL 3/ROOM 3/brick wall/breackaway wall").GetComponent<PlayMakerFSM>();
            PlayMakerFSM precipiceWall = GameObject.Find("UNDERGROUND/Candle Room/_CULLABLE - candle room/_STATIC/cullabe - PRECiPICE/Chess Room/_GAMEPLAY/Broken Chess Wall/click").GetComponent<PlayMakerFSM>();

            CallMethod cliffPlanks = GameObject.Find("TERRAIN/SOUTH SECTOR/_SOUTH GAMEPLAY/CLIFFSIDE ENTRANCE SMASH/PLANKS").GetComponent<PlayMakerFSM>().GetState("State 1").GetFirstActionOfType<CallMethod>();

            tunnelWall.GetState("Wall Destroy").AddFirstAction(cliffPlanks);
            precipiceWall.GetState("Wall Destroy").AddFirstAction(cliffPlanks);
        }
        
        public static void MorningOrConnectCommonPatches() 
        {
            if (ArchipelagoOptions.UpgradeDiskSanity)
            {
                UpgradeDisksOverride(ModInstance.GlobalManager);
            }
            GameItemManager.GetInstance().StartOfDay();
            DraftOverride();
            DarkRoomUIPatch();
            StaticLocationHooks();
            ZeroStepEndingHook();
            AlzaraOverride();
            WallOverride();
            TradingPostOverrides();
            if (ArchipelagoOptions.RoomDraftSanity)
            {
                PickerOverrides();
                OuterDraftOverrides();
            }
            if (!ModInstance.RanStartOfDay)
            {
                ArchipelagoItemManager.OnDayStart();
            }
            ModRoomManager.StartOfDay();
            Plugin.ArchipelagoClient.DeathLinkHandler.KillPlayer();
        }
    }
}