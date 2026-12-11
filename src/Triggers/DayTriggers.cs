using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Patches;
using BluePrinceArchipelago.Rooms;
using BluePrinceArchipelago.Rooms.Pickers;
using BluePrinceArchipelago.Utils;
using UnityEngine;

namespace BluePrinceArchipelago.Triggers
{
    /// <summary>
    ///     Triggers related to the start or end of day.
    /// </summary>
    public static class DayTriggers
    {
        /// <summary>
        ///     Triggers at the Start of a new Day.   
        /// </summary>
        /// <param name="dayNum">The current day as an int</param>
        public static void OnDayStart(int dayNum)
        {
            ModInstance.IsInRun = true;
            DeathLinkHandler.processingDeathLink = false;
            ModInstance.GemManager.SendEvent("Update");
            ModInstance.KeyManager.SendEvent("Update");
            ModInstance.DiceManager.SendEvent("Update");
            ModInstance.StepManager.SendEvent("Update");
            ModInstance.GoldManager.SendEvent("Update");

            // Reload the inventories on day start (in case a scene transition happened).
            GameItemManager.LoadInventories();

            // Reset room in-house counts and reload arrays — game resets pools at the start of each day
            //ModRoomManager.ResetRoomInHouseCounts();
            PickerManager.ReloadArrays();

            // Sync room pools with Archipelago at the start of each day, regardless of when auth happened
            //ModRoomManager.SyncRoomPoolsWithArchipelago();
            if (ModInstance.FirstLoad)
            {
                ArchipelagoItemManager.RegisterItems();
            }
            else
            {
                GameItemManager.GetInstance().ReloadGameObjects();
            }

            // Initialize the Star HUD so it can be properly updated when needed.
            GameObject.Find("__SYSTEM/HUD/Stars").SetActiveRecursively(true);
            if (ArchipelagoClient.Authenticated)
            {
                ModInstance.RanStartOfDay = true;
                FSMPatches.AddedFloorPlanOverrides();
                if (ModInstance.FirstLoad)
                {
                    if (!ArchipelagoClient.StateRebuilt && ArchipelagoClient.Reconnected)
                    {
                        Logging.LogWarning("Rebuilding State");
                        Plugin.ArchipelagoClient.RebuildState();
                    }
                    ModInstance.TrunkManager.Initialize();
                }

                // Release items that were queued while offline/before the run started
                ModInstance.QueueManager.ReleaseAllQueuedItems();
                ModInstance.QueueManager.ReleaseAllQueuedLocations();

                //Reload the Picker Arrays, Resync the room pools with archipelago.
                PickerManager.ReloadArrays();
                ModRoomManager.SyncRoomPoolsWithArchipelago();

                // Handle Start of day code for Permanent items (and maybe curses later).
                if (ArchipelagoOptions.UpgradeDiskSanity)
                {
                    FSMPatches.UpgradeDiskOverride(ModInstance.GlobalManager);
                }
                GameItemManager.GetInstance().StartOfDay();
                GameItemManager.GetInstance().ReplaceItemsWithAP();
                FSMPatches.RoomForcer();
                FSMPatches.StaticLocationHooks();
                FSMPatches.ZeroStepEndingHook();
                FSMPatches.AriesCourtOverride();
                FSMPatches.AlzaraOverride();
                FSMPatches.TradingPostOverrides();
                if (ArchipelagoOptions.RoomDraftSanity)
                {
                    FSMPatches.PickerOverrides();
                    FSMPatches.OuterDraftOverrides();
                }
                Unlocks.AttemptPrePatch(); //Apply patches to the FSMs
                Unlocks.AppleOrchard.PreventDefault();
                Unlocks.WestGatePath.PreventDefault();
                Unlocks.SatelliteDish.PreventDefault();
                GameItemManager.GetInstance().StartOfDay();
                ModRoomManager.StartOfDay();
                
                BluePrinceArchipelago.Items.AlzaraTrap.Trigger();
                Plugin.ArchipelagoClient.DeathLinkHandler.KillPlayer(); // If we have any queued death links, kill the player at the start of the day.
                GameObject AllowanceEnvelope = GameObject.Find("ROOMS/Entrance Hall/_GAMEPLAY/Allowance Envelope");
                AllowanceEnvelope.SetActive(true); 
            }
        }


        /// <summary>
        ///     A function called at the end of a day (when the player loses control of the player object.
        /// </summary>
        public static void OnDayEnd()
        {
            ModInstance.IsInRun = false;
            State.UpdateItems(ArchipelagoClient.ServerData.ReceivedItems); // Update Items once a day so it can automatically add any items that should have been added by the crash.
            Plugin.ArchipelagoClient?.DeathLinkHandler?.SendEndOfDayDeathLink();
            GameItemManager.GetInstance().EndOfDay();
        }
    }
}
