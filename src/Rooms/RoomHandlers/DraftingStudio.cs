using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers
{
    public class DraftingStudio : RoomHandler {

        public DraftingStudio()
        {
            Logging.Log("Initializing Drafting Studio.");
        }

        public override void OnRoomDrafted(GameObject roomGameObject)
        {
            ModInstance.GlobalManager.GetBoolVariable("Clock Tower Unlocked").Value = ModRoomManager.GetRoomByName("CLOCK TOWER").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("The Kennel Unlocked").Value = ModRoomManager.GetRoomByName("THE KENNEL").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("Vestibule Unlocked").Value = ModRoomManager.GetRoomByName("VESTIBULE").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("Dovecote Unlocked").Value = ModRoomManager.GetRoomByName("DOVECOTE").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("Solarium Unlocked").Value = ModRoomManager.GetRoomByName("SOLARIUM").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("Dormitory Unlocked").Value = ModRoomManager.GetRoomByName("DORMITORY").IsUnlocked;
            ModInstance.GlobalManager.GetBoolVariable("Casino Unlocked").Value = ModRoomManager.GetRoomByName("CASINO").IsUnlocked;

            ModRoom room = ModRoomManager.GetRoomByName(roomGameObject.name.ToUpper().Trim());
            var RoomRecords = GameObject.Find("Global Persitent Manager").GetHashTableProxy("RoomRecords").hashTable;
            if (RoomRecords[room.Name].Unbox<int>() == 1)
            {
                Logging.Log("Drafting Studio has been drafted for the first time. Sending floorplan hints.", "RoomHandler");
                GetHints();
            }
        }

        private static void UpdateFloorplanVariable(string boolVariable, string roomName)
        {
            ModInstance.GlobalManager.GetBoolVariable(boolVariable).Value = ModRoomManager.GetRoomByName(roomName).IsUnlocked;
        }

        private static void GetHints()
        {
            List<string> floorplanLocations = ["Floorplan - Dovecote", "Floorplan - Kennel", "Floorplan - Clock Tower", "Floorplan - Solarium", "Floorplan - Dormitory", "Floorplan - Vestibule", "Floorplan - Casino", "Floorplan - Classroom"];
            ArchipelagoClient.LocationManager.GetHints(floorplanLocations);
        } 
    }
}
