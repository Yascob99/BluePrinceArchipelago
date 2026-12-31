using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Events;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Utils;
using UnityEngine;
using System.Collections.Generic;
#if Bep
using TMPro;
#endif
#if ML
using Il2Cpp;
using Il2CppTMPro;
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
                    ModEventHandler.OnOpenReservoirDoor();
                    break;
                case EventID.Basement_Door_Unlocked:
                    if (currentRoom == ROOM.THE_FOUNDATION || currentRoom == ROOM.BASEMENT) ModEventHandler.OnUnlockBasementDoor("The Foundation");
                    if (currentRoom == ROOM.RESERVOIR || currentRoom == ROOM.WELL) ModEventHandler.OnUnlockBasementDoor("The Well");
                    if (currentRoom == ROOM.THE_GROUNDS || currentRoom == ROOM.UNKNOWN) ModEventHandler.OnUnlockBasementDoor("Tunnel Area");
                    break;
                case EventID.Garage_Opened:
                    ModEventHandler.OnOtherLocation("West Gate");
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
                case EventID.Treasure_Trove_Floorplan_Found:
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
            string path = owner.gameObject.GetPath();
            Logging.LogWarning($"Allowance Token Pickup event sent from {owner.gameObject.name} with path {path}", "Events");
            string currentRoom = Algorithm.GetCurrentRoomName();
            if (currentRoom.Contains(ROOM.CLOISTER))
            {
                ModInstance.ModEventHandler.OnAllowanceCollected("Cloister Statue");
                return;
            }
            if (currentRoom == ROOM.ROOM_8)
            {
                //TODO: Implement room 8 token
                return;
            }
            if (currentRoom == ROOM.ENTRANCE_HALL)
            {
                //TODO: Implement Entrance Hall token
                return;
            }
        }

        /// <summary>
        ///     Triggers on Mora Jai box opened.
        /// </summary>
        /// <param name="moraJaiBoxColorCode">The unique Mora Jai box initial pattern code</param>
        public static void MoraJaiBoxSolved(string moraJaiBoxColorCode)
        {
            try
            {
                string locationName = MoraJaiBoxManager.GetLocation(moraJaiBoxColorCode);
                ModInstance.ModEventHandler.OnMoraJaiSolved(locationName);
            }
            catch (KeyNotFoundException)
            {
                Logging.LogError($"Could not find a Mora Jai Box with color code '{moraJaiBoxColorCode}'.");
            }
        }

        /// <summary>
        ///     Triggers when the Sundial is Scorched.
        /// </summary>
        public static void OnSundialScorched() {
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

    /// <summary>
    ///     Handles Mora Jai box color codes.
    /// </summary>
    public static class MoraJaiBoxManager
    {
        private static readonly Dictionary<string, string> MORA_JAI_BOX_VANILLA_COLOR_CODES = new()
        {
            {"1111505515505", "Closed Exhibit"},
            {"7777777797999", "Lost & Found"},
            {"8888898899998", "Master Bedroom"},
            {"2222294242492", "Solarium"},
            {"3333023333699", "Throne of the Blue Prince"},
            {"6666969979666", "Tomb"},
            {"4444799944944", "Trading Post"},
            {"5555057555755", "Tunnel"},
            {"0000000909494", "Underpass"},
            {"4444049424940", "Arch Aries Sanctum"},
            {"5555505555626", "Corarica Sanctum"},
            {"6666464210666", "Eraja Sanctum"},
            {"1111929515820", "Fenn Aries Sanctum"},
            {"8888444878999", "Mora Jai Sanctum"},
            {"0000202000242", "Orinda Aries Sanctum"},
            {"7777779999555", "Verra Sanctum"},
            {"2222292955906", "Nuance Sanctum"},
            {"0000000209997", "Aries Court Monk Statue 1"},
            {"0000596596000", "Aries Court Monk Statue 2"},
            {"0000000999765", "Aries Court Monk Statue 3"},
            {"0000000595494", "Aries Court Monk Statue 4"},
            {"0000597090295", "Aries Court Monk Statue 5"},
            {"0000060999525", "Aries Court Monk Statue 6"},
            {"0000555020626", "Aries Court Monk Statue 7"},
            {"0000024000999", "Aries Court Monk Statue 8"},
        };

        private static readonly Dictionary<string, string> _moraJaiBoxColorCodes = [];

        /// <summary>
        ///     Update the color code of a Mora Jai Box. Used when shuffling Mora Jai Boxes.
        /// </summary>
        /// <param name="oldColorCode">Current Mora Jai box color code</param>
        /// <param name="newColorCode">New Mora Jai box code</param>
        public static void UpdateMoraJaiBoxColorCode(string oldColorCode, string newColorCode)
        {
            if (_moraJaiBoxColorCodes.ContainsKey(newColorCode))
            {
                return; //Already changed
            }
            string updatedLocation = MORA_JAI_BOX_VANILLA_COLOR_CODES[oldColorCode];
            _moraJaiBoxColorCodes.Add(newColorCode, updatedLocation);
        }

        /// <summary>
        ///     Get a Mora Jai box location name from a Mora Jai Box color code.
        /// </summary>
        /// <param name="colorCode"></param>
        /// <returns></returns>
        public static string GetLocation(string colorCode)
        {
            if (_moraJaiBoxColorCodes.ContainsKey(colorCode))
            {
                return _moraJaiBoxColorCodes[colorCode];
            }
            return MORA_JAI_BOX_VANILLA_COLOR_CODES[colorCode];
        }
    }
}
