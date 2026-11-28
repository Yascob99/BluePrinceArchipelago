using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;
#if Bep
using PathologicalGames;
#endif
#if ML
using Il2Cpp;
using Il2CppPathologicalGames;
#endif

namespace BluePrinceArchipelago.Items
{
    /// <summary>
    ///     A Handler for all the Upgrade disks and their associated functions. Upgrade Disks persist across days.
    /// </summary>
    public class UpgradeDisksGameItem : GameItem
    {
        private static readonly List<string> _itemNames = ["ARCHIVES", "TRADING POST DYNAMITE", "TOMB", "COMMISSARY", "FOUNDATION", "FREEZER", "GARAGE", "GREAT HALL", "LOST AND FOUND", "HER LADYSHIPS CHAMBER", "MECHANARIUM", "MORNING ROOM", "OFFICE", "TRADING POST TRADE", "VAULT", "ABANDONED MINE"];
        private static readonly List<string> _roomNames = ["ARCHIVES", "TRADING POST TRADE", "TOMB", "COMMISSARY", "THE FOUNDATION", "FREEZER", "GARAGE", "GREAT HALL", "LOST & FOUND", "HER LADYSHIP'S CHAMBER", "MECHANARIUM", "MORNING ROOM", "OFFICE", "TRADING POST TRADE", "VAULT", "ABANDONED MINE"];
        private static readonly List<string> _usedVariables = ["Upgrade Disc - Archives", "Upgrade Disc - Bootleg", "Upgrade Disc - Cloister", "Upgrade Disc - Commissary", "Upgrade Disc - Foundation", "Upgrade Disc - Freezer", "Upgrade Disc - Garage", "Upgrade Disc - Great Hall", "Upgrade Disc - LostFound", "Upgrade Disc - Master Bedroom", "Upgrade Disc - Mechanarium", "Upgrade Disc - Morning Room", "Upgrade Disc - Office", "Upgrade Disc - Shop", "Upgrade Disc - Tomb", "Upgrade Disc - Torch Room"];

        private readonly int _index;
        private readonly string _upgradeDiskName;
        private readonly string _roomName;
        private readonly string _usedVariableName;
        private bool _used = false;
        private bool _found = false;

        public int Id 
        {
            get { return _index + 1; }
        }

        public string RoomName
        {
            get { return _roomName; }
        }

        public bool Used
        {
            get { return _used; }
        }

        public bool Found
        {
            get { return _found; }
        }

        public UpgradeDisksGameItem(string upgradeDiskName) : base("UPGRADE DISK " + upgradeDiskName, GameObject.Find("__SYSTEM/Upgrade Disks"))
        {
            _index = _itemNames.IndexOf(upgradeDiskName);
            _roomName = _roomNames[_index];
            _usedVariableName = _usedVariables[_index];
        }

        /// <summary>
        ///     Unlocks an upgrade disk location if it exists and hasn't already been found.
        /// </summary>
        /// <returns>If the location was unlocked.</returns>
        public bool UnlockLocation()
        {
            //TODO : The bool might be useless
            if (_found)
            {
                return false;
            }
            UpgradeDiskFound(false);
            return true;
        }


        /// <summary>
        ///     Handles adding unlocked upgrade disks to the the players inventory until they are used.
        /// </summary>
        public void StartOfDay()
        {
            // Skip this Start of Day if it's a reconnect from crash or quit.
            Logging.LogWarning("Updating Upgrade Disk Used States");
            if (!ArchipelagoOptions.UpgradeDiskSanity)
            {
                return;
            }
            if (_archipelagoUnlocked)
            {
                if (!_used)
                {
                    AddToWorld();
                }
                if (_found)
                {
                    UpgradeDiskVariableUsed();
                }
                else
                {
                    UpgradeDiskVariableUnused();
                }
            }
            if (!_upgradeDiskName.Contains("THE FOUNDATION"))
            {
                return;
            }
            // Despawn Foundation Upgrade Disk
            if (_found)
            {
                Transform foundationSpawn = GameObject.Find("UNDERGROUND").transform.Find("Below Foundation (Cullable)").Find("Below Foundation - Prefab").Find("_GAMEPLAY").Find("5");
                if (foundationSpawn.childCount > 0)
                {
                    Logging.LogWarning("Despawning Foundation Upgrade Disk.");
                    GameObject.Destroy(foundationSpawn.GetChild(0).gameObject);
                }
                return;
            }
            GameObject gameObject = GameObject.Find("UNDERGROUND").transform.Find("Below Foundation (Cullable)").Find("Below Foundation - Prefab").Find("_GAMEPLAY").Find("5").gameObject;
            if (gameObject == null)
            {
                Logging.LogWarning("Unable to Successfuly Spawn Upgrade Disk");
                return;
            }
            Quaternion rot = gameObject.transform.rotation;
            Transform spawnedTransform = PoolManager.Pools["Pickup"].Spawn(GameObjectExtensions.FindGameObject("UPGRADE DISK").transform, Vector3.zero, rot);
            if (spawnedTransform == null)
            {
                Logging.LogWarning("Unable to Successfuly Spawn Upgrade Disk");
                return;
            }
            spawnedTransform.SetParent((gameObject.transform == null) ? null : gameObject.transform, true);
            Logging.LogWarning("Foundation Upgrade Disk Successfully spawned.");
        }

        /// <summary>
        ///     Handles setting the game state when an upgrade disk is used.
        /// </summary>
        public void OnUsed()
        {
            int id = _index + 1;
            Logging.Log($"Upgrade With ID {id} used.", "UpgradeDisks");
            if (_used)
            {
                Logging.LogWarning("Unable to set Location as used, Upgrade Disk already used.", "UpgradeDisks");
                return;
            }
            if (!_used)
            {
                UpgradeDiskUsed();
            }
            // Prevent the bool for being set for trading post trade specifically.
            if (_found && _upgradeDiskName != "TRADING POST TRADE")
            {
                UpgradeDiskVariableUsed();
            }
            else
            {
                UpgradeDiskVariableUnused();
            }
        }

        /// <summary>
        ///     Sends the location for the found upgrade disk.   
        /// </summary>
        public void OnFind()
        {
            Logging.LogWarning(_name);
            if (_found)
            {
                Logging.LogWarning($"Upgrade disk {_name} already found");
                return;
            }
            UpgradeDiskFound();
            UpgradeDiskVariableUsed();
        }

        public void OnTrade()
        {
            if (!_upgradeDiskName.Contains("TRADING POST TRADE"))
            {
                Logging.LogError($"The Upgrade Disk : {_name}, can not be traded.");
                return;
            }
            if (!_found)
            {
                UpgradeDiskFound();
            }
        }

        /// <summary>
        ///     A sanity check for despawning Upgrade disks that shouldn't be spawned.
        /// </summary>
        /// <param name="spawnedObj">The spawned object.</param>
        public void OnSpawn(GameObject spawnedObj)
        {
            if (spawnedObj == null)
            {
                Logging.LogWarning($"Unable to despawn Upgrade Disk in {_roomName}, spawnedObj does not exist.");
                return;
            }
            if (ArchipelagoOptions.UpgradeDiskSanity && _found)
            {
                GameObject.Destroy(spawnedObj);
                Logging.LogWarning($"Despawned Upgrade Disk in {_roomName}, since it has been found before.");
            }
            Logging.LogWarning($"Unable to despawn Upgrade Disk in {_roomName}, location is not a valid location.");
        }

        /// <summary>
        ///     Handles adding an upgrade disk to the inventory.
        /// </summary>
        public override void AddToWorld()
        {
            // If UpgradeDiskSanity is off, prevent adding it to inventory.
            if (!ArchipelagoOptions.UpgradeDiskSanity)
            {
                return;
            }
            if (!_archipelagoUnlocked)
            {
                ArchipelagoUnlocked();
            }
            Logging.LogWarning("Attempting To Add Upgrade Disk to Inventory.");
            GameObject inventoryGameObject = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory");
            //PlayMakerFSM inventory = inventoryGameObject.GetFsm("Inventory Icons");
            PlayMakerArrayListProxy inventoryIcons = inventoryGameObject.GetArrayListProxy("Inventory Icons");
            GameObject icon = GameItemManager.GetIconGameObject("UPGRADE DISK");
            PlayMakerArrayListProxy upgradeDisks = _inventoryGameObject.GetArrayListProxy("upgrade disk pickup");

            if (icon != null && inventoryIcons != null)
            { 
                // Prevent adding the same Upgrade disk multiple times.
                int upgradeId = _index + 1;
                if (!upgradeDisks.Contains(upgradeId))
                {
                    upgradeDisks.Add(upgradeId, "Integer");
                    GameItemManager.PickedUp.Add(GameItemManager.GetInventoryItem("UPGRADE DISK"), "GameObject");
                    inventoryIcons.Add(icon, "GameObject");
                }
            }
        }

        private void SetUsedVariable(bool value)
        {
            ModInstance.GlobalPersistentManager.GetComponent<PlayMakerFSM>().GetBoolVariable(_usedVariableName).Value = value;
        }

        private void UpgradeDiskVariableUsed()
        {
            SetUsedVariable(true);
        }

        private void UpgradeDiskVariableUnused()
        {
            SetUsedVariable(false);
        }

        private void UpgradeDiskFound(bool sendLocation = true)
        {
            _found = true;
            UpdateUpgradeDiskSaveData();
            if (sendLocation) 
            { 
                ModInstance.ModEventHandler.OnUgradeDiskFound(_roomName);
            }
        }

        private void UpgradeDiskUsed()
        {
            _used = true;
            UpdateUpgradeDiskSaveData();
        }

        private static void UpdateUpgradeDiskSaveData()
        {
            State.UpdateUpgradeDiskData();
        }
    }
}