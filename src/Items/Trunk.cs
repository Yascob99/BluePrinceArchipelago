using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Rooms;
using BluePrinceArchipelago.Utils;
using UnityEngine;
#if Bep
using PathologicalGames;
using TMPro;
#endif
#if ML
using Il2CppPathologicalGames;
using Il2CppTMPro;
#endif
using System.Collections.Generic;


namespace BluePrinceArchipelago.Items
{
    /// <summary>
    ///     The manager that tracks how many of which trunks have been opened.
    /// </summary>
    public class TrunkManager
    {
        private const int MAX_TRUNK_COUNT = 100;
        private const int NO_MORE_TRUNKS = -1;
        private const string TRUNK_LOG_TAG = "TRUNK";

        public Dictionary<string, bool> TrunkHooked { get; set; } = [];

        // Gets set to true if a trunk was spawned in the timing between the room being spawned and item code finishing it's execution.
        public bool TrunkSpawned = false;

        public bool CheckingForTrunkSpawn = false;

        public int TrunkChance { get; set; } = 0;

        /// <summary>
        ///     When a trunk is opened.
        /// </summary>
        public static void OnTrunkOpen()
        {
            string currentRoom = GameObject.Find("__SYSTEM/HUD/Room Text").GetComponent<TextMeshPro>().text.ToTitleCase();
            int trunkNumber = GetNextTrunkLocationNumber(currentRoom);
            if (trunkNumber != NO_MORE_TRUNKS)
            {
                ModInstance.ModEventHandler.OnTrunkOpened(currentRoom, trunkNumber);
            }
        }

        private static int GetNextTrunkLocationNumber(string roomName)
        {
            for (int i = 1; i <= MAX_TRUNK_COUNT; ++i)
            {
                string locationName = GetTrunkLocation(roomName, i);
                Logging.Log(locationName, TRUNK_LOG_TAG);
                if (!ArchipelagoClient.LocationManager.IsLocationInPlay(locationName))
                {
                    Logging.Log("Location not in play, all trunks in this room collected", TRUNK_LOG_TAG);
                    return NO_MORE_TRUNKS; //No more trunks in this room
                }
                if (!ArchipelagoClient.LocationManager.IsLocationChecked(locationName))
                {
                    Logging.Log($"Location found, number: {i}", TRUNK_LOG_TAG);
                    return i;
                }
                Logging.Log("Location already collected, continuing", TRUNK_LOG_TAG);
            }
            // All 100 trunks obtained, impressive!
            return NO_MORE_TRUNKS;
        }

        public void TrySpawnTrunk(ModRoom room) {
            CheckingForTrunkSpawn = false; //Set it to false, just in case.
            Logging.Log($"Attempting to Spawn Trunk in {room.Name}.\n\tTrunk Spawned: {TrunkSpawned}", "Trunks");
            // Check if a trunk was spawned by the item code. If not attempt a trunk spawn.
            if (RoomHasTrunkLocationLeft(room.Name) && !TrunkSpawned) {
                Logging.Log($"Room has trunk locations.", "Trunks");
                // Check if the player rolled a trunk on the additional trunk chance.
                int TrunkRNG = new System.Random().Next(100) + 1;
                Logging.Log($"Rolling to spawn trunk with {TrunkChance} and Rolled RNG of {TrunkRNG}", "Trunks");
                if (TrunkChance >= TrunkRNG)
                {
                    if (TryInstantiateTrunk(room))
                    {
                        Logging.Log($"Trunk Spawned Successfully in {room.Name}", "Trunks");
                    }
                }
            }
            TrunkSpawned = false;
        }

        private static string GetTrunkLocation(string roomName, int trunkNumber)
        {
            return $"Locked Trunk - {roomName.ToTitleCase()} - {trunkNumber}";
        }

        private static bool RoomHasTrunkLocationLeft(string roomName)
        {
            return (GetNextTrunkLocationNumber(roomName) != NO_MORE_TRUNKS);
        }

        private static bool TryInstantiateTrunk(ModRoom room) {
            GameObject roomGameObject = ModRoomManager.GetRoomInstance(room.Name.ToTitleCase());
            if (roomGameObject != null) {
                List<GameObject> TrunkSpawns = roomGameObject.FindChildGameObjectsRecursive("TRUNK SPWN", true);
                // For now only attempt to spawn trunks in rooms that have 1 definitive spawn. Later will need special handling for rooms with more than one spawn.
                if (TrunkSpawns.Count == 1) {
                    
                    Transform TrunkPrefab = GetTrunkPrefab();
                    if (TrunkPrefab != null) {
                        // Use the PoolManager to spawn the Trunk.
                        PoolManager.Pools["Pickup"].Spawn(TrunkPrefab, TrunkSpawns[0].transform.position, TrunkSpawns[0].transform.rotation);
                    }
                    return true;
                }
            }
            return false;
        }

        private static Transform GetTrunkPrefab() { 
            SpawnPool ItemSpawnPool = GameObjectExtensions.FindInHierarchy("__SYSTEM/Pickup Spawn Pools").GetComponent<SpawnPool>();
            return ItemSpawnPool?.prefabs["TRUNK"] ?? null;
        }
    }
}
