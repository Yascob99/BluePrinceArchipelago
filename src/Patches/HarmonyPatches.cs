using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Triggers;
using BluePrinceArchipelago.Utils;
using HarmonyLib;

#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using System;
using System.Linq;
using UnityEngine;

namespace BluePrinceArchipelago.Patches
{
    /// <summary>
    ///     Patches related to item/rooms being spawned by the game.
    /// </summary>
    public class ItemPatches
    {
        [HarmonyPatch(typeof(PmtSpawn), "OnEnter")]
        [HarmonyPostfix]
        static void PostFix(PmtSpawn __instance, ref GameObject __state)
        {
            if (__instance != null)
            {
                Logging.Log("PmtSpawn OnEnter Postfix called.");
                GameObject obj = __instance.gameObject?.value;
                string poolName = __instance.poolName?.value;
                GameObject transformObj = __instance.spawnTransform?.value;
                GameObject spawnedObj = __instance.spawnedGameObject?.value;
                // Unsure why this results in a null object in some instances.
                if (poolName == "Pickup" && obj != null)
                {
                    ItemTriggers.OnAfterItemSpawned(obj, poolName, transformObj, spawnedObj);
                    //Can theoritically replace the game object spawned by replacing the __instance.gameObject.
                }
            }

            if (__state != null)
            {
                Logging.Log("PmtSpawn OnEnter Postfix calling OnAfterRoomSpawned.");
                RoomTriggers.OnAfterRoomSpawned(__state);
            }
        }
        [HarmonyPatch(typeof(PmtSpawn), "OnEnter")]
        [HarmonyPrefix]
        static void PreFix(PmtSpawn __instance, ref GameObject __state) {
            GameObject obj = __instance.gameObject?.value;
            string poolName = __instance.poolName?.value;
            GameObject transformObj = __instance.spawnTransform?.value;
            GameObject spawnedObj = __instance.spawnedGameObject?.value;
            if (poolName == "Rooms")
            {
                RoomTriggers.OnBeforeRoomSpawned(obj, transformObj);
                __state = obj; // Store the room GameObject in __state to be used in the Postfix
            }
            else
            {
                OtherGameObjectTriggers.OnBeforeOtherSpawn(obj, poolName, transformObj);
            }
        }
    }

    /// <summary>
    ///     Patches related to Rooms and drafting.
    /// </summary>
    public class RoomPatches {
        [HarmonyPatch(typeof(RoomDraftHelper), nameof(RoomDraftHelper.StartDraft))]
        [HarmonyPostfix]
        static void PostFix()
        {
            DraftTriggers.OnAfterDraftInitialize();
        }
        [HarmonyPatch(typeof(RoomDraftHelper), nameof(RoomDraftHelper.StartDraft))]
        [HarmonyPrefix]
        static void Prefix() {
            DraftTriggers.OnDraftBeforeInitialize();
        }
        [HarmonyPatch(typeof(OuterDraftManager), nameof(OuterDraftManager.StartDraft))]
        [HarmonyPrefix]
        static void OuterDraftPrefix()
        {
            DraftTriggers.OnBeforeOuterDraftStart();
        }

    }

    /// <summary>
    ///     Patches related to events.
    /// </summary>
    public class EventPatches {

        public static int depth = 0;

        public static int steamDepth = 0;

        [HarmonyPatch(typeof(SendEvent), "OnEnter")]
        [HarmonyPrefix]
        static void PreFix(SendEvent __instance)
        {
            try
            {
                FsmEventTarget target = __instance.eventTarget;
                FsmEvent sendEvent = __instance.sendEvent;
                string targetType = target == null ? "" : target.target.ToString();
                DelayedEvent delayedEvent = __instance.delayedEvent;
                FsmFloat delay = __instance.delay;
                bool isDelayed = false;
                if (delay.value > 0) {
                    isDelayed = true;
                }
                string eventName = sendEvent?.name;
                targetType = target?.target.ToString() ?? "";
                string targetName = target?.gameObject?.gameObject?.name ?? "";
                string SenderName = __instance.owner != null ? __instance.owner.name ?? __instance.owner.gameObject.name : "Unknown";
                Logging.Log($"{SenderName} Sending {eventName} to {targetType}: {targetName}", "Events");
                // Attempt to find the name of the GameObject being targeted.
                if (targetName.Trim() == "")
                {
                    GameObject targetObj = target?.gameObject?.gameObject?.value;
                    if (targetObj != null && !isDelayed)
                    {
                        targetName = targetObj.name;
                    }
                    else if (isDelayed)
                    {
                        targetName = delayedEvent?.eventTarget?.gameObject?.gameObject?.name ?? "";
                        if (targetName.Trim() == "")
                        {
                            targetName = delayedEvent?.eventTarget?.gameObject?.gameObject?.value?.name ?? "";
                        }
                    }
                }
                if (eventName.Contains("Allowance Token Pickup"))
                {
                    EventTriggers.AllowanceTokenPickup(__instance.owner);
                }
                else if (targetName == "Trunk Counter" && eventName == "Update Subtract")
                {
                    TrunkTriggers.OnTrunkOpened();
                }
                else if (targetName == "Upgrade Disks" && eventName == "Go")
                {
                    // Queues the Upgrade Disk Upgrade so operations involving PlayMakerArrayListProxies can be performed on the main thread.
                    PlayMakerArrayListProxy UpgradeIDs = ModInstance.UpgradeDisksObj.GetComponent<PlayMakerArrayListProxy>();
                    int length = UpgradeIDs.arrayList.Count;
                    int i = 0;
                    int id = -1;
                    bool exit = false;
                    while (i < length && !exit)
                    {
                        try
                        {
                            id = UpgradeIDs.GetItemAt(i).Unbox<int>();
                        }
                        catch
                        {
                            id = -1;
                            Logging.LogWarning("Error While attempting to convert Array item to integer");
                        }
                        if (id > -1)
                        {
                            if (ModInstance.QueueManager.AddUpgradeUsedToQueue(i))
                            {
                                exit = true;
                                ModInstance.QueueManager.AddUpgradeUsedToQueue(id);
                            }
                        }
                        i++;
                    }

                }
                else if (targetName == "Global Manager" && eventName.Contains("Pickup"))
                {
                    Logging.Log(eventName, "Events");
                    if (eventName.Contains("Upgrade"))
                    {
                        UpgradeDiskTriggers.OnUpgradeDiskPickedUp();
                    }
                }
                else if (eventName == "Go" && target?.gameObject?.gameObject?.Value?.transform?.parent?.name == "PLAN PICKER")
                {
                    DraftTriggers.OnBeforeFloorPlanAdds();
                }
            }
            catch (Exception e)
            {
                Logging.LogError(e, "EventPatches");
            }
        }

        // Fixes an error when an empty substring is passed to the GetSubstring method.
        [HarmonyPatch(typeof(GetSubstring), "DoGetSubstring")]
        [HarmonyPrefix]
        static bool DoGetFsmBoolPostfix(GetSubstring __instance) {
            try
            {
                if (__instance.stringVariable != null && __instance.storeResult != null)
                {
                    if (__instance.stringVariable.Value.Length == 0) {
                        __instance.storeResult.Value = "";
                        return false;
                    }
                    __instance.storeResult.Value = __instance.stringVariable.Value.Substring(__instance.startIndex.Value, __instance.length.Value);
                }

            }
            catch (Exception e) {
                Logging.LogError($"Error Getting substring: {e.Message}");
            }
            return false;
        }

        [HarmonyPatch(typeof(StatsLogger), "BeginDay", [typeof(int)])]
        [HarmonyPostfix]
        static void PostFix(int dayNum) { 
            DayTriggers.OnDayStart(dayNum);
        }
        [HarmonyPatch(typeof(StatsLogger), "Record_Event", [typeof(EventID), typeof(EventFilter)])]
        [HarmonyPostfix]
        static void RecordEventPostFix(EventID id)
        {
            EventTriggers.OnStatsLoggerRecordEvent(id);
        }

        [HarmonyPatch(typeof(StatsLogger), nameof(StatsLogger.EndDay))]
        [HarmonyPostfix]
        static void EndDayPostfix(StatsLogger __instance)
        {
            Logging.Log("StatsLogger EndDay Postfix called.", "DeathLink");
            DayTriggers.OnDayEnd();
        }

        // The game will throw an error when falling back to closet. This prevents the error from filling up the log.
        // It seems this function isn't what sets the rooms to closet, something else does and that causes the validation function to fail.
        [HarmonyPatch(typeof(RoomDraftHelper), nameof(RoomDraftHelper.PerformValidation))]
        [HarmonyPrefix]
        static bool PerformValidationPreFix(RoomDraftHelper __instance) {
            // Run the PerformValidation function once, but run it in a try catch so it's error doesn't break stuff too much.
            if (EventPatches.depth == 0) {
                EventPatches.depth++;
                try
                {
                    __instance.PerformValidation();

                }
                catch
                {
                    DraftTriggers.OnDraftValidationFailed();
                }
                EventPatches.depth = 0;
                return false;
            }
            return true;
        }

        // Prevents the log from being spammed by this 
        [HarmonyPatch(typeof(IsUsingTextlessAction), nameof(IsUsingTextlessAction.OnEnter))]
        [HarmonyPrefix]
        static bool SteamAPIFix(IsUsingTextlessAction __instance)
        {
            try
            {
                __instance.PerformAction();
            }
            catch
            {
                Logging.Log("Steam Error: Steamworks was not Initialized.", "Steam");
            }
            __instance.Finish();
            return false;
        }
    }

    static class MoraJaiBoxControllerPatch
    {
        [HarmonyPatch(typeof(MorajaiController), "Start")]
        [HarmonyPrefix]
        public static void MoraJaiBoxControllerStartPrefix(MorajaiController __instance)
        {
            Logging.LogWarning($"vanilla MoraJai code: {__instance.colorCode}", nameof(MoraJaiBoxControllerPatch));
            if (Archipelago.ArchipelagoOptions.MoraJaiBoxColorCodes == null)
            {
                Logging.LogWarning("MoraJaiBoxColorCodes is null", "DEBUG");
                return;
            }

            string vanillaColorCode = __instance.colorCode;
            string path = __instance.gameObject.GetPath();

            Logging.LogWarning($"path: {path}", "DEBUG");
            Logging.LogWarning("Server Dict Mora Jai Box", "DEBUG");
            foreach (var item in Archipelago.ArchipelagoOptions.MoraJaiBoxColorCodes)
            {
                Logging.LogWarning($"Key: '{item.Key}'\t Value: '{item.Value}' ", "DEBUG");
            }
            
            if (Archipelago.ArchipelagoOptions.MoraJaiBoxColorCodes.Any(kvp => path.Contains(kvp.Key, StringComparison.InvariantCultureIgnoreCase)))
            {
                string newColorCode = Archipelago.ArchipelagoOptions.MoraJaiBoxColorCodes.First(kvp => path.Contains(kvp.Key, StringComparison.InvariantCultureIgnoreCase)).Value;
                __instance.colorCode = newColorCode;
                MoraJaiBoxManager.UpdateMoraJaiBoxColorCode(vanillaColorCode, newColorCode);
            }
        }

        [HarmonyPatch(typeof(MorajaiController), "CheckCorners")]
        [HarmonyPostfix]
        public static void OnMoraJaiBoxCornerCheckPostfix(MorajaiController __instance)
        {
            if (!__instance.hasSolved)
            {
                return;
            }
            Logging.LogWarning($"Mora Jai Box solved", "DEBUG");
            EventTriggers.MoraJaiBoxSolved(__instance.colorCode);
        }
    }
}
