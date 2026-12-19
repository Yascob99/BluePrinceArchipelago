using BluePrinceArchipelago.Archipelago;
using Archipelago.MultiClient.Net.Models;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Rooms.RoomHandlers;
using BluePrinceArchipelago.Utils;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using TMPro;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
using Il2CppTMPro;
#endif
using System.Collections.Generic;
using UnityEngine;



namespace BluePrinceArchipelago.Items
{
    public class GameUniqueItem : GameItem
    {
        private readonly bool _isPrespawn;
        private readonly bool _isPersistent = false;

        private readonly List<GameObject> _gameModelInstancesWithSwirly = [];

        private readonly bool _isCommissary = false;
        private readonly bool _isDig = false;
        private readonly bool _isLocksmith = false;

        private readonly CallMethod _commissaryEvent = null;
        private readonly CallMethod _digEvent = null;
        private readonly CallMethod _locksmithEvent = null;

        private static readonly Dictionary<string, string> COMMISSARY_STATES = new()
        {
            {"MAGNIFYING GLASS", "Mag Glass" },
            {"SHOVEL", "Shovel Purchase"},
            {"SALT SHAKER", "Salt Shaker Purchase"},
            {"COMPASS", "Compass Purchase"},
            {"SLEDGE HAMMER", "Sledge Hammer Purchase"},
            {"SLEEPING MASK", "Sleep Mask Purchase"},
            {"RUNNING SHOES", "Running Shoes Purchase"},
            {"METAL DETECTOR", "MEtal Detector Purchase"}
        };

        private static readonly Dictionary<string, string> DIG_STATES = new()
        {
            {"BROKEN LEVER", "Broken Lever" },
            {"VAULT KEY 149", "Vault Key 149"},
            {"VAULT KEY 233", "Vault Key 233"},
            {"VAULT KEY 304", "Vault Key 304"},
            {"VAULT KEY 370", "Vault Key 370"},
            {"SILVER KEY", "Silver Key"},
            {"SECRET GARDEN KEY", "Secret Garden Key"},
            {"STOPWATCH", "Stopwatch"},
            {"KNIGHTS SHIELD", "Knight's Sheild"}
        };

        private static readonly Dictionary<string, string> LOCKSMITH_STATES = new()
        {
            {"SECRET GARDEN KEY", "Secret Garden Key Purchase"},
            {"PRISM KEY_0", "Prism Key Purchase"},
            {"SILVER KEY", "Silver Key Purchase"},
            {"CAR KEYS", "Car Keys Purchase"},
            {"MASTER KEY", "Master Key Purchase"},
            {"LOCK PICK KIT", "Lockpick Kit Purchase"}
        };


        /// <summary>
        ///     Creates a UniqueItem
        /// </summary>
        /// <param name="name">The name of the object.</param>
        /// <param name="isPreSpawn">If the item is usually in the prespawn list. Defualts to true.</param>
        /// <param name="isPersistent">If the item is persists across scene transitions.</param>
        /// <param name="shopTags">What shops the item can be in.</param>
        public GameUniqueItem(string name, bool isPreSpawn = true, bool isPersistent = false, List<string> shopTags = null) : base(name, GameItemManager.GetInventoryItem(name))
        {
            _isPrespawn = isPreSpawn;
            _isPersistent = isPersistent;
            List<string> shopTagList = shopTags ?? [];
            foreach (string tag in shopTagList)
            {
                if (tag == "Commissary")
                {
                    _isCommissary = true;
                }
                else if (tag == "Dig")
                {
                    _isDig = true;
                }
                else if (tag == "Locksmith")
                {
                    _isLocksmith = true;
                }
            }
            CustomFsmMethodManager.AddItemPickedUpMethod(this);
            if (_isCommissary)
            {
                CustomFsmMethodManager.AddItemBoughtMethod(this);
                _commissaryEvent = CustomFsmMethodManager.GetCallMethod(CustomFsmMethodManager.GetItemBoughtMethodName(name));
            }
            if (_isDig)
            {
                CustomFsmMethodManager.AddItemDugUpMethod(this);
                _digEvent = CustomFsmMethodManager.GetCallMethod(CustomFsmMethodManager.GetItemDugUpMethodName(name));
            }
            if (_isLocksmith)
            {
                CustomFsmMethodManager.AddItemBoughtMethod(this);
                _locksmithEvent = CustomFsmMethodManager.GetCallMethod(CustomFsmMethodManager.GetItemBoughtMethodName(name));
            }
        }

        /// <summary>
        ///     Removes the item from the prespawn and estate pool.
        /// </summary>
        public void RemoveFromSpawnPoolIfFoundButNotUnlocked()
        {
            if (_received)
            {
                return;
            }

            // If item has been found and is not unlocked, remove it from the pool. Otherwise Vanilla behavior.
            if (_found && !_received)
            {
                //TODO Duplication
                if (GameItemManager.PreSpawn.Contains(_inventoryGameObject))
                {
                    GameItemManager.PreSpawn.Remove(_inventoryGameObject, "GameObject");
                }
                if (GameItemManager.EstateItems.Contains(_inventoryGameObject))
                {
                    GameItemManager.EstateItems.Remove(_inventoryGameObject, "GameObject");
                }
            }
        }

        /// <summary>
        ///     Handles adding the item to the inventory.
        /// </summary>
        public override void AddToWorld()
        {
            Logging.LogWarning(_name);
            if (_inventoryGameObject == null && _isPrespawn)
            {
                _inventoryGameObject = GameItemManager.GetInventoryItem(_name);
            }

            if (_inventoryGameObject == null)
            {
                Logging.LogError($"Could not add {_name} to inventory, game object not found.");
                return;
            }
            if (Commissary.CommissaryStates.ContainsKey(_name))
            {
                //Re-enable commissary purchases of the item.
                Commissary.CanStock.Add(_name);
            }
            // This may not cause it to re-trigger.
            // Disable this game action so it doesn't try and display 2 UIs.
            Logging.LogWarning($"Attempting to add {_name} to Inventory");
            GameObject InventoryGO = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory");
            PlayMakerArrayListProxy InventoryIcons = InventoryGO.GetArrayListProxy("Inventory Icons");
            GameObject icon = GameItemManager.GetIconGameObject(_name);
            if (icon != null && InventoryIcons != null)
            {
                GameItemManager.PickedUp.AddIfUnique(_inventoryGameObject);
                InventoryIcons.Add(icon, "GameObject");
                GameItemManager.PreSpawn.RemoveIfExists(_name);
                if (_name == ITEM.RUNNING_SHOES)
                {
                    ModInstance.RunningEngine.SendEvent("Update");
                }
                if (_name == ITEM.STOPWATCH)
                {
                    GameObject.Find("__SYSTEM/STOPWATCH controller").GetComponent<PlayMakerFSM>().SendEvent("Begin");
                }
                return;
            }
            Logging.LogError($"Error finding a game object while giving item {_name}.\n" +
                $"Inventory game object is null: {InventoryGO == null}.\n" +
                $"Inventory icons us null: {InventoryIcons == null}.\n" +
                $"Icon is null: {icon == null}.");
        }

        public override void StartOfDay()
        {
            RemoveFromSpawnPoolIfFoundButNotUnlocked();
            OverrideShopAndDigActions();
            DespawnMicrochipsIfFoundButNotUnlocked();
        }

        private void OverrideShopAndDigActions()
        {
            if (_isCommissary)
            {
                FsmState state = ModInstance.CommissaryMenu?.GetState(COMMISSARY_STATES[_name.Trim()]);
                DisableItemInMenu(state, _commissaryEvent);
            }
            if (_isDig)
            {
                FsmState state = ModInstance.DigEngine?.GetState(DIG_STATES[_name.Trim()]);
                DisableItemInMenu(state, _digEvent);
            }
            if (_isLocksmith)
            {
                // Does not load properly unless loaded like so.
                FsmState state = GameObject.Find("UI OVERLAY CAM").transform.Find("Locksmith Menu").gameObject.GetComponent<PlayMakerFSM>().GetState(LOCKSMITH_STATES[_name.Trim()]);
                DisableItemInMenu(state, _locksmithEvent);
            }
        }

        private void DespawnMicrochipsIfFoundButNotUnlocked()
        {
            if (_found && !_received)
            {
                if (_name == ITEM.MICROCHIP_SMALL)
                {
                    GameObject.Find("TERRAIN/_GAMEPLAY (terrain)/New Clue Dig - menu/COUNTERTOP").SetActive(false);
                    return;
                }
                if (_name == ITEM.MICROCHIP_MIDDLE_SIZED)
                {
                    GameObject.Find("ROOMS/Entrance Hall/_GAMEPLAY/VASES/Vase 2 BROKEN/MICRO 2 SPAWN").SetActive(false);
                    return;
                }
                if (_name == ITEM.MICROCHIP_LARGE)
                {
                    GameObject.Find("TERRAIN/EAST SECTOR/_GROTTO/_GROTTO GAMEPLAY/Microchip Pillar/Microchip 3").SetActive(false);
                    return;
                }
            }
        }

        private void DisableItemInMenu(FsmState state, CallMethod replacedAction)
        {
            if (state == null)
            {
                return;
            }
            state.AddAction(replacedAction);
            //If the item is not unlocked, prevent it from being added to inventory.
            if (!_received)
            {
                //Disable the actions that add the item to inventory.
                state.DisableActionsOfType<ArrayListAdd>();
            }
        }

        public void ReplaceUniqueItemWithArchipelagoItem()
        {
            ChangePickUpAction();
            if (!_found)
            {
                AddSwirlyOnSpawnedItem();
                return;
            }
            if (_isPersistent)
            {
                RemoveUniqueItemAPSwirly();
            }
        }

        private void AddSwirlyOnSpawnedItem()
        {
            GameObject spawnObj = FindSpawnObject() ?? _inventoryGameObject;
            AddSwirly(spawnObj);
            ReplaceNotifications(spawnObj);
        }

        private void ChangePickUpAction()
        {
            if (_received && _found)
            {
                return; //Vanilla behavior
            }
            if (_name == ITEM.MICROCHIP_SMALL)
            {
                FsmState state1 = ModInstance.GlobalManager.GetState("Microchip Pickup");
                FsmState state2 = ModInstance.GlobalManager.GetState("Microchip Pickup 4");
                AlterPickUpBehavior(state1);
                AlterPickUpBehavior(state2);
                return;
            }
            FsmState state = GameItemManager.GetPickupState(_name);
            AlterPickUpBehavior(state);
        }

        private void AlterPickUpBehavior(FsmState pickUpState)
        {
            if (pickUpState == null)
            {
                Logging.LogError($"Pick up state is null for unique item {_name}");
                return;
            }
            if (!_received)
            {
                pickUpState.DisableActionsOfType<ArrayListAdd>();
            }
            if (!_found)
            {
                pickUpState.AddAction(CustomFsmMethodManager.GetCallMethod(CustomFsmMethodManager.GetItemPickedUpMethodName(_name)));
            }
        }

        /// <summary>
        ///     Removes the AP Swirlies from Unique items, for use when the swirlies need to be removed mid-day.
        /// </summary>
        private void RemoveUniqueItemAPSwirly()
        {
            GameObject spawnObj = FindSpawnObject();
            if (spawnObj == null)
            {
                spawnObj = _inventoryGameObject;
            }
            if (spawnObj == null)
            {
                Logging.LogWarning($"Unable to change spawn prefab for {_name}, error finding prefab with name: {_name}(Clone)001");
                return;
            }
            // Delete the AP Swirly SubObject.
            if (spawnObj.transform.FindChild("AP Swirlie") != null)
            {
                GameObject.Destroy(spawnObj.transform.FindChild("AP Swirlie").gameObject);
            }
        }


        /// <summary>
        ///     Finds the spawned version of an item icon,
        /// </summary>
        /// <returns>The GameObject of the inventory Icon.</returns>
        private GameObject FindSpawnObject()
        {
            string name = _name.Replace("_0", "");
            string instanceName = name + "(Clone)001";
            GameObject spawnObj = ModInstance.PickupSpawnPool.transform.FindChild(instanceName)?.gameObject;
            if (spawnObj == null)
            {
                instanceName = name + " (Clone)001";
                spawnObj = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory/" + instanceName);
            }
            if (spawnObj == null)
            {
                GameItemManager.GetInventoryItem(name);
            }
            return spawnObj;
        }

        public void UpdateGameObject(GameObject newGameObject)
        {
            _inventoryGameObject = newGameObject;
        }

        private void SendLocation()
        {
            if (_name == ITEM.CABINET_KEY_PATIO)
            {
                ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Patio");
            }
            else if (_name == ITEM.CABINET_KEY_LAUNDRY)
            {
                ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Laundry Room");
            }
            else if (_name == ITEM.CABINET_KEY_TUNNEL)
            {
                ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Tunnel Area Past Crates");
            }
            else
            {
                ModInstance.QueueManager.AddLocationToQueue($"First Pickup - {_name.ToTitleCase()}");
            }
        }

        public override void OnFind()
        {
            if (_found)
            {
                Logging.LogWarning($"{_name} has already been found. Cancelling first pick up actions.");
                return;
            }
            _found = true;
            RemoveUniqueItemAPSwirly();
            RemoveAllSwirlies();
            SendLocation();
        }

        public override void OnSpawn(GameObject spawnedObj)
        {
            Logging.Log($"Item Spawned: {_name}.", "Items");
            // If the item is not already in the inventory
            if (_received)
            {
                FsmState state = GameItemManager.GetPickupState(_name);
                if (state == null)
                {
                    Logging.LogError($"Could not find unique item pickup state for {_name}");
                    return;
                }
                if (_name == ITEM.MICROCHIP_SMALL)
                {
                    FsmState state1 = ModInstance.GlobalManager.GetState("Microchip Pickup");
                    FsmState state2 = ModInstance.GlobalManager.GetState("Microchip Pickup 4");
                    state1.EnableActionsOfType<ArrayListAdd>();
                    state2.EnableActionsOfType<ArrayListAdd>();
                }
                else
                {
                    state.EnableActionsOfType<ArrayListAdd>();
                }
            }
            else if (_found)
            {
                // If the item has been found before but isn't unlocked, destroy the spawned object.
                Logging.LogWarning("Despawning Item.");
                GameObject.Destroy(spawnedObj);
            }
        }

    } 
}