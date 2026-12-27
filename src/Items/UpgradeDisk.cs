using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;
using BluePrinceArchipelago.Rooms;
using System;
#if Bep
using PathologicalGames;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using TMPro;
#endif
#if ML
using Il2Cpp;
using Il2CppPathologicalGames;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
using Il2CppTMPro;
#endif

namespace BluePrinceArchipelago.Items
{
    /// <summary>
    ///     A Handler for all the Upgrade disks and their associated functions. Upgrade Disks persist across days.
    /// </summary>
    public class UpgradeDisk : GameItem
    {
        private static readonly List<string> _itemNames = ["ARCHIVES", "TRADING POST DYNAMITE", "TOMB", "COMMISSARY", "FOUNDATION", "FREEZER", "GARAGE", "GREAT HALL", "LOST AND FOUND", "HER LADYSHIPS CHAMBER", "MECHANARIUM", "MORNING ROOM", "OFFICE", "TRADING POST TRADE", "VAULT", "ABANDONED MINE"];
        private static readonly List<string> _roomNames = [ROOM.ARCHIVES, ROOM.TRADING_POST, ROOM.TOMB, ROOM.COMMISSARY, ROOM.THE_FOUNDATION, ROOM.FREEZER, ROOM.GARAGE, ROOM.GREAT_HALL, ROOM.LOST_AND_FOUND, ROOM.HER_LADYSHIPS_CHAMBER, ROOM.MECHANARIUM, ROOM.MORNING_ROOM, ROOM.OFFICE, ROOM.TRADING_POST, ROOM.VAULT, ROOM.ABANDONED_MINE];
        private static readonly List<string> _usedVariables = ["Upgrade Disc - Archives", "Upgrade Disc - Bootleg", "Upgrade Disc - Cloister", "Upgrade Disc - Commissary", "Upgrade Disc - Foundation", "Upgrade Disc - Freezer", "Upgrade Disc - Garage", "Upgrade Disc - Great Hall", "Upgrade Disc - LostFound", "Upgrade Disc - Master Bedroom", "Upgrade Disc - Mechanarium", "Upgrade Disc - Morning Room", "Upgrade Disc - Office", "Upgrade Disc - Shop", "Upgrade Disc - Tomb", "Upgrade Disc - Torch Room"];

        private readonly int _index;
        private readonly string _upgradeDiskName;
        private readonly string _roomName;
        private readonly string _usedVariableName;
        private bool _used = false;

        public int Id 
        {
            get { return _index + 1; }
        }

        public string RoomName
        {
            get { return _roomName; }
        }

        public UpgradeDisk(string name) : base(name)
        {
            _upgradeDiskName = name.Replace("UPGRADE DISK ", "");
            _index = _itemNames.IndexOf(_upgradeDiskName);
            _roomName = _roomNames[_index];
            _usedVariableName = _usedVariables[_index];
        }

        /// <summary>
        ///     Handles adding unlocked upgrade disks to the the players inventory until they are used.
        /// </summary>
        public override void StartOfDay()
        {
            // Skip this Start of Day if it's a reconnect from crash or quit.
            if (!ArchipelagoOptions.UpgradeDiskSanity)
            {
                return;
            }
            if (_received)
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
        public override void OnUsed()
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
        public override void OnFind()
        {
            Logging.LogWarning(_name);
            if (_found)
            {
                Logging.LogWarning($"Upgrade disk {_name} already found");
                return;
            }
            UpgradeDiskFound();
            RemoveAllSwirlies();
            UpgradeDiskVariableUsed();
        }

        public override void OnTrade()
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
        public override void OnSpawn(GameObject spawnedObj)
        {
            if (spawnedObj == null)
            {
                Logging.LogError($"Unable to despawn Upgrade Disk in {_roomName}, spawnedObj does not exist.");
                return;
            }
            if (ArchipelagoOptions.UpgradeDiskSanity && _found)
            {
                GameObject.Destroy(spawnedObj);
                Logging.LogWarning($"Despawned Upgrade Disk in {_roomName}, since it has been found before.");
                return;
            }
        }

        /// <summary>
        ///     Handles adding an upgrade disk to the inventory.
        /// </summary>
        public override void AddToWorld()
        {
            Logging.LogWarning("Attempting To Add Upgrade Disk to Inventory.");
            GameObject inventoryGameObject = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory");
            //PlayMakerFSM inventory = inventoryGameObject.GetFsm("Inventory Icons");
            PlayMakerArrayListProxy inventoryIcons = inventoryGameObject.GetArrayListProxy("Inventory Icons");
            GameObject icon = GameItemManager.GetIconGameObject("UPGRADE DISK");
            PlayMakerArrayListProxy upgradeDisks = GameObject.Find("__SYSTEM/Upgrade Disks").GetArrayListProxy("upgrade disk pickup");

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

        /// <summary>
        /// Update upgrade disk state without updating local save. To use ONLY when reading local save.
        /// Otherwise you want to use the Found property.
        /// </summary>
        internal void SetUpgradeDiskToFoundState()
        {
            _found = true;
        }

        /// <summary>
        /// Update upgrade disk state without updating local save. To use ONLY when reading local save.
        /// Otherwise you want to use the Used property.
        /// </summary>
        internal void SetUpgradeDiskToUsedState()
        {
            _used = true;
        }

        public static string LocationNameToDiskName(string locationName)
        {
            return locationName.Replace("Upgrade Disk - ", "UPGRADE DISK ").Replace("'", "").Replace("&", "AND").Replace("The Foundation", "FOUNDATION").ToUpper();
        }

        protected override void PlaceSwirlyOnGameInstance(Transform instance, GameObject archipelagoGameObject)
        {
            if (_name == ITEM.UPGRADE_DISK_COMMISSARY)
            {
                SwirlyInFrontOfTheDisk(instance, archipelagoGameObject);
                return;
            }
            base.PlaceSwirlyOnGameInstance(instance, archipelagoGameObject);
        }

        protected override void PlaceSwirlyInNotification(Transform instance, GameObject archipelagoGameObject)
        {
            SwirlyInFrontOfTheDisk(instance, archipelagoGameObject);
        }

        private static void SwirlyInFrontOfTheDisk(Transform instance, GameObject archipelagoGameObject)
        {
            GameObject APswirly = archipelagoGameObject.transform.GetChild(0).gameObject;
            APswirly.transform.parent = instance.transform;
            APswirly.transform.localPosition = new Vector3(0f, 0.085f, 0.02f);
            APswirly.transform.localRotation = Quaternion.Euler(0f, 90f, 90f);
            APswirly.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }

        //TODO: Delete if unused
        public static string DiskNameToLocationName(string diskName)
        {
            return diskName.Replace("LADYSHIPS", "LADYSHIP\'s").Replace("AND ", "& ").Replace("FOUNDATION", "THE FOUNDATION");
        }

        public GameObject GetGameInstance()
        {
            int id = _index + 1;
            if (id < 10)
            {
                return GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)00{id}")?.gameObject;
            }
            return GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)0{id}")?.gameObject;
        }

        private static GameObject GetItemDropObject(string location, GameObject roomInstance)
        {
            return location switch
            {
                ROOM.ARCHIVES => roomInstance.transform.Find("_GAMEPLAY/Hero Filing Cabinet/Draw 04/INTERIOR 4/1").gameObject,
                ROOM.TRADING_POST => roomInstance.transform.Find("_CULLABLE/_Non Static/AFTER EXPLOSION/2").gameObject,
                ROOM.TOMB => roomInstance.transform.Find("_CULLABLE/_GAMEPLAY/Sliding Wall A Anchor/Gold Pay Off/3").gameObject,
                ROOM.COMMISSARY => roomInstance.transform.Find("_GAMEPLAY/ITEMS FOR SALE").gameObject,
                ROOM.THE_FOUNDATION => GameObject.Find("UNDERGROUND").transform.Find("Below Foundation (Cullable)").Find("Below Foundation - Prefab").Find("_GAMEPLAY").Find("5").gameObject,
                ROOM.FREEZER => roomInstance.transform.Find("_GAMEPLAY/ICE DOORS/Door 20/6").gameObject,
                ROOM.GARAGE => roomInstance.transform.Find("_GAMEPLAY/TrunkSpawn/1 Spawn/7").gameObject,
                ROOM.LOST_AND_FOUND => roomInstance.transform.Find("_GAMEPLAY/9").gameObject,
                ROOM.HER_LADYSHIPS_CHAMBER => roomInstance.transform.Find("_GAMEPLAY").Find("_Pickup Items").Find("10").gameObject,
                ROOM.MECHANARIUM => roomInstance.transform.Find("_GAMEPLAY/11").gameObject,
                ROOM.MORNING_ROOM => roomInstance.transform.Find("_GAMEPLAY/_Pickup Items/12").gameObject,
                ROOM.OFFICE => roomInstance.transform.Find("_GAMEPLAY/_Pickup Items/13").gameObject,
                ROOM.VAULT => roomInstance.transform.Find("_GAMEPLAY").Find("Lockers").Find("Locker 304").Find("304 Spwn").Find("15").gameObject,
                ROOM.ABANDONED_MINE => GameObjectExtensions.FindInHierarchy("UNDERGROUND/Candle Room/_CULLABLE - candle room/_GAMEPLAY/Mine Joint Pillar/16"),
                _ => null,
            };
        }

        /// <summary>
        ///     Overrides the Upgrade Disk drop logic for the given location to the correct values. Some need different handling (notably
        /// </summary>
        /// <param name="location">The Location of the Upgrade Disk</param>
        /// <param name="checkState">The Name of the state the check is on.</param>
        /// <param name="transition">The name of the transition.</param>
        /// <param name="toState">The name of the final state.</param>
        public void ChangeItemDropFSM(string location, string checkState, string transition, string toState)
        {
            GameObject itemDropObject = null;
            GameObject roomInstance = null;
            try
            {
               
                if (location != ROOM.FOUNDATION && location != ROOM.ABANDONED_MINE)
                {
                    roomInstance = ModRoomManager.GetRoomInstance(location);
                }
                itemDropObject = GetItemDropObject(location, roomInstance);
                ChangeItemDropFSM(itemDropObject, checkState, transition, toState);

            }
            catch (Exception ex)
            {
                Logging.LogError($"Error: Unable get Upgrade Disk Drop object or failure changing FSM.\n{ex.Message}", "UpgradeDisks");
            }
            
        }

        public void ChangeItemDropFSM(GameObject itemDropObject, string checkState, string transition, string toState)
        {
            try
            {
                PlayMakerFSM itemDropFSM = itemDropObject.GetComponent<PlayMakerFSM>();
                FsmBool canSpawnDisk = itemDropFSM.GetBoolVariable("CanSpawnDisk");
                canSpawnDisk.Value = _found;
                itemDropFSM.GetState(checkState).GetFirstActionOfType<BoolTest>().boolVariable = canSpawnDisk;
                itemDropFSM.GetState(checkState).ChangeTransition(transition, toState);
                itemDropFSM.GetState(toState).AddAction(
                new SetFsmBool()
                {
                    fsmName = "FSM",
                    gameObject = new FsmOwnerDefault()
                    {
                        gameObject = itemDropObject,
                        ownerOption = OwnerDefaultOption.SpecifyGameObject,
                    },
                    variableName = "CanSpawnDisk",
                    setValue = false,
                    everyFrame = false,
                });
            }
            catch (Exception e)
            {
                Logging.LogError($"Error while changing upgrade disk logic: {e.Message}", "UpgradeDisks");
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
            UpdateUpgradeDiskSaveData(false);
            if (sendLocation) 
            { 
                if (_roomName == ROOM.TRADING_POST)
                {
                    ModInstance.ModEventHandler.OnUgradeDiskFound(_upgradeDiskName);
                    return;
                }
                ModInstance.ModEventHandler.OnUgradeDiskFound(_roomName);
            }
        }

        protected override void OnFindHook()
        {
            UpgradeDiskFound(false);
        }

        private void UpgradeDiskUsed()
        {
            _used = true;
            UpdateUpgradeDiskSaveData(true);
        }

        private void UpdateUpgradeDiskSaveData(bool updateUsed)
        {
            State.UpdateUpgradeDiskData(_upgradeDiskName, updateUsed);
        }
    }
}