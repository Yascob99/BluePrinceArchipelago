using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Events;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Rooms.RoomHandlers;
using BluePrinceArchipelago.Utils;
using UnityEngine;
using BluePrinceArchipelago.UI;
using BluePrinceArchipelago.Resources;

#if Bep
using TMPro;
#endif
#if ML
using Il2Cpp;
using Il2CppTMPro;
using MelonLoader;
#endif

namespace BluePrinceArchipelago.Triggers
{
    /// <summary>
    ///     Triggers related to various game Events
    /// </summary>
    public static class EventTriggers
    {
        /// <summary>
        ///     Triggered whenever an event it recorded by the Game's StatLogger.
        /// </summary>
        /// <param name="id">The Enum EventID of the event being recorded.</param>
        public static void OnStatsLoggerRecordEvent(EventID id)
        {
            ModEventHandler ModEventHandler = ModInstance.ModEventHandler;
            Logging.Log($"Stats being recorded for {id}.", "StatEvents");
            if (!ArchipelagoClient.Authenticated) return;
            string currentRoom = GameObject.Find("__SYSTEM/HUD/Room Text")?.GetComponent<TextMeshPro>()?.text ?? "";

            switch (id)
            {
                case EventID.Room_46_reached:
                    DeathLinkHandler.OnRoom46FirstEntered();
                    if (ArchipelagoOptions.GoalType == GoalType.option_room46)
                    {
                        GoalTriggers.OnRoom46Goal();
                    }
                    else
                    {
                        ModEventHandler.OnFirstDrafted("Room 46");
                    }
                    break;
                case EventID.Antechamber_entered:
                    if (ArchipelagoOptions.GoalType == GoalType.option_antechamber)
                    {
                        GoalTriggers.OnAntechamberGoal();
                    }
                    else
                    {
                        ModEventHandler.OnFirstDrafted("Antechamber");
                    }
                    break;
                case EventID.Throne_Room_Event:
                    if (ArchipelagoOptions.GoalType == GoalType.option_ascend)
                    {
                        GoalTriggers.OnAscendGoal();
                    }
                    break;

                case EventID.Boudoir_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter 4");
                    break;
                case EventID.Drawing_Room_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter SIX");
                    break;
                case EventID.Study_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter 2");
                    break;
                case EventID.Office_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter ∞");
                    break;
                case EventID.Drafting_Studio_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter 5");
                    break;
                case EventID.Shelter_Safe_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter VII");
                    break;
                // This may be sent by things it isn't supposed to. May need to find new hook.
                case EventID.Mayait_Opened:
                    ModEventHandler.OnRedLetterRead("Red Letter 1");
                    break;
                case EventID.Foundation_Elevator_Lowered:
                    ModEventHandler.OnLowerFoundationElevator();
                    break;
                case EventID.Basement_Puzzle_Solved:
                    ModEventHandler.OnOtherLocation("Open Basement to Reservoir Door", "Solve Basement Puzzle");
                    break;
                case EventID.Basement_Door_Unlocked:
                    if (currentRoom == ROOM.THE_FOUNDATION || currentRoom == ROOM.BASEMENT) ModEventHandler.OnUnlockBasementDoor("The Foundation");
                    if (currentRoom == ROOM.RESERVOIR || currentRoom == ROOM.WELL) ModEventHandler.OnUnlockBasementDoor("The Well");
                    if (currentRoom == ROOM.THE_GROUNDS || currentRoom == ROOM.UNKNOWN) ModEventHandler.OnUnlockBasementDoor("Tunnel Area");
                    break;
                case EventID.Garage_Opened:
                    //TODO possibly handle Garage opening as a separate puzzle check so that gate can be unlocked with just west gate path sent
                    break;
                case EventID.Gas_Orchard:
                    ModEventHandler.OnGasValveTurned("Orchard");
                    break;
                case EventID.Gas_Gemstone:
                    ModEventHandler.OnGasValveTurned("Gemstone Cavern");
                    break;
                case EventID.Gas_Hovel:
                    ModEventHandler.OnGasValveTurned("Hovel");
                    break;
                case EventID.Gas_Schoolhouse:
                    ModEventHandler.OnGasValveTurned("Schoolhouse");
                    break;
                case EventID.Basement_Wall_Knocked:
                    ModEventHandler.OnWallBreak("Basement to Sealed Entrance");
                    break;
                case EventID.Secret_Garden_Knocked:
                    ModEventHandler.OnWallBreak("Secret Garden");
                    break;
                case EventID.Greenhouse_Knocked:
                    ModEventHandler.OnWallBreak("Greenhouse");
                    break;
                case EventID.Weight_Room_Knocked:
                    ModEventHandler.OnWallBreak("Weight Room");
                    break;
                case EventID.Cliffside_Knocked:
                    if (currentRoom == ROOM.THE_GROUNDS || currentRoom == ROOM.SEALED_ENTRANCE) ModEventHandler.OnWallBreak("Grounds to Sealed Entrance");
                    if (currentRoom == ROOM.THE_PRECIPICE) ModEventHandler.OnWallBreak("The Precipice");
                    if (currentRoom == ROOM.UNKNOWN) ModEventHandler.OnWallBreak("Tunnel Area");
                    break;
                case EventID.Conservatory_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Conservatory");
                    break;
                case EventID.Planetarium_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Planetarium");
                    break;
                case EventID.Lost_and_Found_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Lost and Found");
                    break;
                case EventID.Treasure_Trove_Floorplan_Found: // TODO: This is doesn't work in vanilla, will need to re-hook it elsewhere
                    ModEventHandler.OnFloorplanFound("Treasure Trove");
                    break;
                case EventID.Throne_Room_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Throne Room");
                    break;
                case EventID.Mechanarium_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Mechanarium");
                    break;
                case EventID.Tunnel_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Tunnel");
                    break;
                case EventID.Closed_Exhibit_Floorplan_Found:
                    ModEventHandler.OnFloorplanFound("Closed Exhibit");
                    break;
                case EventID.Dovecote_Added:
                    ModEventHandler.OnFloorplanFound("Dovecote");
                    break;
                case EventID.Kennel_Added:
                    ModEventHandler.OnFloorplanFound("Kennel");
                    break;
                case EventID.Casino_Added:
                    ModEventHandler.OnFloorplanFound("Casino");
                    break;
                case EventID.Clocktower_Added:
                    ModEventHandler.OnFloorplanFound("Clock Tower");
                    break;
                case EventID.Classroom_Added:
                    ModEventHandler.OnFloorplanFound("Classroom");
                    break;
                case EventID.Solarium_Added:
                    ModEventHandler.OnFloorplanFound("Solarium");
                    break;
                case EventID.Vestibule_Added:
                    ModEventHandler.OnFloorplanFound("Vestibule");
                    break;
                case EventID.Dormitory_Added:
                    ModEventHandler.OnFloorplanFound("Dormitory");
                    break;
                case EventID.Tomb_Solved:
                    ModEventHandler.OnTombPuzzleSolved("1");
                    break;
                case EventID.Natural_Order_Opened:
                    ModEventHandler.OnTombPuzzleSolved("2");
                    break;
                case EventID.Sigil_Solved_Arch_Aries:
                case EventID.Sigil_Solved_Corarica:
                case EventID.Sigil_Solved_Eraja:
                case EventID.Sigil_Solved_Fenn_Aries:
                case EventID.Sigil_Solved_Mora_Jai:
                case EventID.Sigil_Solved_Nuance:
                case EventID.Sigil_Solved_Orinda_Aries:
                case EventID.Sigil_Solved_Verra:
                    ModEventHandler.OnSanctumSolve(id.ToString().Replace("Sigil_Solved_", "").Replace("_", " "));
                    break;
                case EventID.Torch_Chamber_Lit:
                    ModEventHandler.OnOtherLocation("Open the Torch Chamber Shortcut", "Torch Chamber Lit");
                    break;
                case EventID.Moon_Pendant_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("MOON PENDANT"));
                    break;
                case EventID.Master_Key_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("MASTER KEY"));
                    break;
                case EventID.Chronograph_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("CHRONOGRAPH"));
                    break;
                case EventID.Silver_Spoon_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("SILVER SPOON"));
                    break;
                case EventID.Emerald_Bracelet_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("EMERALD BRACELET"));
                    break;
                case EventID.Ornate_Compass_Purchased:
                    ModEventHandler.OnFirstFound(ArchipelagoItemManager.GetUniqueItem("ORNATE COMPASS"));
                    break;
                case EventID.Orchard_Unlocked:
                    PermanentUnlockTriggers.OnAppleOrchardUnlock();
                    break;
                case EventID.West_Path_Gate_Unlocked:
                    PermanentUnlockTriggers.OnWestGatePathUnlock();
                    break;
                case EventID.Gemstone_Cavern_Unlocked:
                    PermanentUnlockTriggers.OnGemstoneCavernsUnlock();
                    break;
                case EventID.Satellite_Raised:
                    PermanentUnlockTriggers.OnSatelliteRaised();
                    break;
                case EventID.Blackbridge_Powered:
                    PermanentUnlockTriggers.OnBlackBridgeGrottoUnlock();
                    break;
                case EventID.Alzara_1:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 1");
                    break;
                case EventID.Alzara_2:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 2");
                    break;
                case EventID.Alzara_3:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 3");
                    break;
                case EventID.Alzara_4:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 4");
                    break;
                case EventID.Alzara_5:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 5");
                    break;
                case EventID.Alzara_6:
                    ModEventHandler.OnOtherLocation("Alzara Fortune 6");
                    break;
            }
        }

        /// <summary>
        ///     Triggers on the AllowanceToken Being picked up.
        /// </summary>
        /// <param name="owner">The GameObject that sent the event.</param>
        public static void AllowanceTokenPickup(GameObject owner)
        {
            bool matched = false;
            var path = owner.gameObject.GetPath();
            Logging.LogWarning($"Allowance Token Pickup event sent from {owner.gameObject.name} with path {path}", "Events");
            foreach (var roomHandler in RoomHandler.RoomHandlers.Values)
            {
                foreach (var token in roomHandler.AllowanceTokens)
                {
                    if (path.ToUpper().Contains(token.ToUpper()))
                    {
                        Logging.LogWarning($"Allowance Token matched for room handler {roomHandler.GetType().Name} with token {token}", "ArchipelagoEvents");
                        roomHandler.OnAllowanceTokenCollected(token);
                        matched = true;
                    }
                }
            }
            if (!matched)
            {
                Logging.LogWarning($"No matching room handler found for Allowance Token Pickup event with path {path}.", "ArchipelagoEvents");
            }
        }

        /// <summary>
        ///     Triggers when the Sundial is Scorched.
        /// </summary>
        public static void OnSundailScorched() {
            ModInstance.ModEventHandler.OnOtherLocation("Scorch Sundial");
        }

        /// <summary>
        ///     Triggers on the Allowance token being picked up.
        /// </summary>
        public static void OnAllowanceEnvelopePickedUp() {
            ArchipelagoItemManager.GivePermanentItems();
        }

        public static void OnEntranceHallVaseBroken(string location)
        {
            ModInstance.ModEventHandler.OnVaseBroken(location);
        }
    }
}
