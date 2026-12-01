using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;
using Archipelago.MultiClient.Net.Models;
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
        private bool _found = false;

        public int Id 
        {
            get { return _index + 1; }
        }

        public string RoomName
        {
            get { return _roomName; }
        }

        public bool Found
        {
            get { return _found; }
            set { UpgradeDiskFound(false); }
        }

        public UpgradeDisk(string name) : base(name, GameObject.Find("__SYSTEM/Upgrade Disks"))
        {
            _upgradeDiskName = name.Replace("UPGRADE DISK ", "");
            _index = _itemNames.IndexOf(_upgradeDiskName);
            _roomName = _roomNames[_index];
            _usedVariableName = _usedVariables[_index];
        }

        /// <summary>
        ///     Handles adding unlocked upgrade disks to the the players inventory until they are used.
        /// </summary>
        public void StartOfDay()
        {
            // Skip this Start of Day if it's a reconnect from crash or quit.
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
            Logging.LogWarning($"Adding {_name} to inventory.\nReceived : {_archipelagoUnlocked}\nFound : {_found}\nUsed : {_used}", "Debug");
            if (!_archipelagoUnlocked)
            {
                ArchipelagoUnlocked();
            }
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

        public void AddSwirlyEffect(GameObject prefab)
        {
            int id = _index + 1;
            GameObject spawnObj;
            // Get the APswirly Component of the Prefab and reparent it to the spawn prefab.
            if (id < 10)
            {
                spawnObj = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)00{id}")?.gameObject;
            }
            else
            {
                spawnObj = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)0{id}")?.gameObject;
            }
            if (spawnObj == null)
            {
                return;
            }
            GameObject APGO = GameObject.Instantiate(prefab, spawnObj.transform.position, spawnObj.transform.rotation);
            // Get the APswirly Component of the prefab
            GameObject APswirly = APGO?.transform?.GetChild(0)?.gameObject;
            if (APswirly != null)
            {
                APswirly.transform.parent = spawnObj.transform.GetChild(0);
                GameObject.Destroy(APGO);
            }
        }

        public void ReplaceUpgradeDiskNotifications()
        {
            // Skips Trading Post Trade Disk, which has no normal pickup location.
            if (_name == ITEM.UPGRADE_DISK_TRADING_POST_TRADE)
            {
                return;
            }
            int id = _index + 1;
            GameObject item;
            if (id < 10)
            {
                item = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)00{id}")?.gameObject;
            }
            else
            {
                item = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)0{id}")?.gameObject;
            }
            string scoutname = $"Upgrade Disk - {DiskNameToLocationName(_upgradeDiskName).ToTitleCase()}"; 
            GameObject You___Message = GameObject.Find("UI OVERLAY CAM/You Found Text/You Found Upgrade Disk - " + _upgradeDiskName.ToTitleCase());
            if (_name == ITEM.UPGRADE_DISK_COMMISSARY)
            {
                You___Message = GameObject.Find("UI OVERLAY CAM/You Found Text/You Bought Upgrade Disk - " + _upgradeDiskName.ToTitleCase());
            }
            if (You___Message == null)
            {
                Logging.LogWarning($"Unable to find You___ Notification for {scoutname.ToTitleCase()}");
                return;
            }
            Transform itemModel = You___Message.transform.FindRecursive("Floppy Disk", true);
            if (itemModel == null)
            {
                Logging.LogWarning($"Unable to find the item model for Upgrade Disk - {_upgradeDiskName.ToTitleCase()}");
                return;
            }

            //Instantiate a the AP Object at the original's position
            GameObject APGO = GameObject.Instantiate(item.transform.GetChild(0).gameObject, itemModel.position, itemModel.rotation, itemModel.parent);
            APGO.transform.localScale = itemModel.localScale;
            APGO.name = itemModel.name;
            itemModel.gameObject.DestroyAllChildren();
            APGO.MoveChildrenTo(itemModel.gameObject);

            GameObject.Destroy(APGO);

            //Import the template Text Prefab.  
            GameObject textPrefab = ModInstance.Prefabs.GetChild("You Found Text Template");

            // Get the location ID of our first pickup.
            long locationid = Plugin.ArchipelagoClient.GetLocationFromName(scoutname);
            // Find the the details of the item that will be sent on pickup.
            ScoutedItemInfo scout = null;


            if (locationid != -1 && ArchipelagoClient.ServerData.LocationItemMap.ContainsKey(locationid))
            {
                scout = ArchipelagoClient.ServerData.LocationItemMap[locationid];
            }


            // Get the variables for creating our custom pickup message.
            string playerName = scout?.Player?.Name ?? "";
            //Check if item is being used.
            if (playerName == "")
            {
                Logging.LogWarning($"Unable to scout location for Upgrade Disk - {_upgradeDiskName.ToTitleCase()}");
                return;
            }

            string scoutItemName = scout?.ItemName ?? "";
            //TODO add logic for the descriptions to be different based on item importance.
            Logging.Log($"scoutItemName");
            string description = "";

            string[] itemWords = scoutItemName.Split(" ");
            if (itemWords.Length < 4)
            {
                scoutItemName = string.Join("\n", itemWords);
            }
            else
            {
                scoutItemName = scoutItemName.Minragged();
            }
            int FirstLetterCount = 0;
            int ItemNameCount = 0;
            int DescriptionCount = 0;
            // Update all the fonts and words to be correct

            Transform textObjects = You___Message.transform.Find("Text/GameObject");

            GameObject textObject = GameObject.Instantiate(textPrefab, textObjects.position, textObjects.rotation);
            Transform FirstFirstLetter = null;
            Transform FirstItemName = null;
            //Get rid of the original Text.
            Transform Prescription = textObject.transform.FindChild("Prescription");
            Transform Description = textObject.transform.FindChild($"Description (2)");
            List<GameObject> toDestroy = new List<GameObject>();
            for (int i = 0; i < textObjects.transform.childCount; i++)
            {

                Transform textChild = textObjects.gameObject.transform.GetChild(i);

                TextMeshPro text;
                if (!textChild.TryGetComponent<TextMeshPro>(out text))
                {
                    toDestroy.Add(textChild.gameObject);
                    continue;
                }

                // Add the name of the player who owns the item being spawned.
                if (textChild.name.Contains("Prescription"))
                {
                    textChild.name = "Prescription";
                    textChild.SetLocalPositionAndRotation(Prescription.localPosition, Prescription.localRotation);
                    textChild.transform.localScale = Prescription.transform.localScale;

                    // Handle names ending in s with proper apostrophe convention
                    if (playerName.ToLower().EndsWith('s'))
                    {
                        text.text = $"{playerName}'";
                    }
                    else
                    {
                        text.text = $"{playerName}'s";
                    }
                }
                else
                {

                    // The first letter of each word in the item name is handled differently.
                    if (textChild.name.StartsWith("First Letter"))
                    {

                        if (FirstLetterCount != 0)
                        {
                            toDestroy.Add(textChild.gameObject);
                        }
                        else
                        {
                            textChild.name = $"First Letter ({FirstLetterCount + 1})";
                            Transform FirstLetter = textObject.transform.FindChild($"First Letter ({FirstLetterCount + 1})");
                            textChild.SetLocalPositionAndRotation(FirstLetter.localPosition, FirstLetter.localRotation);
                            textChild.transform.localScale = FirstLetter.localScale;
                            FirstFirstLetter = textChild;
                            text.text = scoutItemName.Substring(0, 1);
                            FirstLetterCount++;
                        }

                    }
                    // The rest of the word in the item name.
                    else if (textChild.name.StartsWith("Item Name"))
                    {
                        if (ItemNameCount != 0)
                        {
                            toDestroy.Add(textChild.gameObject);
                        }
                        else
                        {

                            FirstItemName = textChild;
                            textChild.name = $"Item Name ({ItemNameCount + 1})";

                            Transform ItemName = textObject.transform.FindChild($"Item Name ({ItemNameCount + 1})");
                            textChild.SetLocalPositionAndRotation(ItemName.localPosition, ItemName.localRotation);
                            textChild.transform.localScale = ItemName.localScale;
                            text.text = scoutItemName.ToUpper().Substring(1);
                            text.horizontalAlignment = HorizontalAlignmentOptions.Left;
                            ItemNameCount++;
                        }

                    }
                    // Handle the item description.
                    else if (textChild.name.StartsWith("Description"))
                    {

                        textChild.name = "Description";
                        textChild.SetLocalPositionAndRotation(Description.transform.localPosition, Description.transform.localRotation);
                        textChild.transform.localScale = Description.transform.localScale;
                        if (DescriptionCount == 0)
                        {
                            text.text = description;
                            text.horizontalAlignment = HorizontalAlignmentOptions.Right;
                        }
                        else
                        {
                            toDestroy.Add(textChild.gameObject);
                        }
                    }
                    //Something else got mixed into the item prefab.
                    else
                    {
                        Logging.Log($"An extra game object was found, removing object \"{textChild.name}\"");
                        toDestroy.Add(textChild.gameObject);
                    }

                }
            }

            //Destroy all the game objects slated to be destroyed.
            foreach (GameObject desObj in toDestroy)
            {
                GameObject.Destroy(desObj);
            }
            GameObject.Destroy(textObject);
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

        public static string DiskNameToLocationName(string diskName)
        {
            return diskName.Replace("LADYSHIPS", "LADYSHIP\'s").Replace("AND ", "& ").Replace("FOUNDATION", "THE FOUNDATION");
        }

        private static GameObject GetItemDropObject(string location)
        {
            return location switch
            {
                ROOM.ARCHIVES => ModRoomManager.GetRoomInstance(ROOM.ARCHIVES).transform.Find("_GAMEPLAY/Hero Filing Cabinet/Draw 04/Draw 04/1").gameObject,
                ROOM.TRADING_POST => ModRoomManager.GetRoomInstance(ROOM.TRADING_POST).transform.Find("_CULLABLE/_Non Static/AFTER EXPLOSION/2").gameObject,
                ROOM.TOMB => ModRoomManager.GetRoomInstance(ROOM.TOMB).transform.Find("_CULLABLE/_GAMEPLAY/Sliding Wall A Anchor/Gold Pay Off/3").gameObject,
                ROOM.COMMISSARY => ModRoomManager.GetRoomInstance(ROOM.COMMISSARY).transform.Find("_GAMEPLAY/ITEMS FOR SALE").gameObject,
                ROOM.THE_FOUNDATION => GameObject.Find("UNDERGROUND").transform.Find("Below Foundation (Cullable)").Find("Below Foundation - Prefab").Find("_GAMEPLAY").Find("5").gameObject,
                ROOM.FREEZER => ModRoomManager.GetRoomInstance(ROOM.FREEZER).transform.Find("_GAMEPLAY/ICE DOORS/Door 20/6").gameObject,
                ROOM.GARAGE => ModRoomManager.GetRoomInstance(ROOM.GARAGE).transform.Find("_GAMEPLAY/TrunkSpawn/1 Spawn/7").gameObject,
                ROOM.LOST_AND_FOUND => ModRoomManager.GetRoomInstance(ROOM.LOST_AND_FOUND).transform.Find("_GAMEPLAY/9").gameObject,
                ROOM.HER_LADYSHIPS_CHAMBER => ModRoomManager.GetRoomInstance(ROOM.HER_LADYSHIPS_CHAMBER).transform.Find("_GAMEPLAY/_Pickup Items/10").gameObject,
                ROOM.MECHANARIUM => ModRoomManager.GetRoomInstance(ROOM.MECHANARIUM).transform.Find("_GAMEPLAY/11").gameObject,
                ROOM.MORNING_ROOM => ModRoomManager.GetRoomInstance(ROOM.MORNING_ROOM).transform.Find("_GAMEPLAY/_Pickup Items/12").gameObject,
                ROOM.OFFICE => ModRoomManager.GetRoomInstance(ROOM.OFFICE).transform.Find("_GAMEPLAY/_Pickup Items/13").gameObject,
                ROOM.VAULT => ModRoomManager.GetRoomInstance(ROOM.VAULT).transform.Find("_GAMEPLAY/Lockers/Locker 304/304 Spwn/15").gameObject,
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

            try
            {
                GameObject itemDropObject = GetItemDropObject(location);
                ChangeItemDropFSM(itemDropObject, checkState, transition, toState);
            }
            catch (Exception)
            {
                Logging.LogError("Error: Unable to Get Room Instance when attempting to change upgrade disk drop logic.", "UpgradeDisks");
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
                ModInstance.ModEventHandler.OnUgradeDiskFound(_roomName);
            }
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