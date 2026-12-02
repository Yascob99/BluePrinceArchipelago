using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Utils;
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
using UnityEngine;

namespace BluePrinceArchipelago.Triggers
{
    /// <summary>
    ///     Triggers related to Items
    /// </summary>
    public static class ItemTriggers
    {
        private const string MECHANARIUM_UPGRADE_DISK_TRANSFORM_NAME = "UPGRADE SPWN";
        private const string LOST_AND_FOUND_UPGRADE_DISK_TRANSFORM_NAME = "UPGRADE DISK SPWN";

        /// <summary>
        ///     Triggered by a Unique item being spawned.
        /// </summary>
        /// <param name="obj">The GameObject of the spawned item.</param>
        /// <param name="poolName">The PoolName of the spawned item's spawn pool.</param>
        /// <param name="transformObj">The GameObject with contains the position data for where the item will be spawned.</param>
        /// <param name="spawnedObj">The GameObject for the spawned object.</param>
        public static void OnAfterItemSpawned(GameObject obj, string poolName, GameObject transformObj, GameObject spawnedObj) 
        {
            GameUniqueItem item;
            try
            {

                item = GameItemManager.GetInstance().GetGameUniqueItem(obj.name);
            }
            catch (Exception)
            {
                item = null;
            }
            //Check if Connected in before replacing items.
            if (ArchipelagoClient.Authenticated)
            {
                if (item != null)
                {
                    Logging.Log($"Item Spawned: {item.Name}.", "Items");
                    FsmState state = GameItemManager.GetPickupState(obj.name);
                    // If the item is not already in the inventory
                    if (item.IsUnlocked)
                    {
                        if (item.Name == ITEM.MICROCHIP_SMALL)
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
                    else if (item.HasBeenFound)
                    {
                        // If the item has been found before but isn't unlocked, destroy the spawned object.
                        Logging.LogWarning("Despawning Item.");
                        GameObject.Destroy(spawnedObj);
                    }
                }
            }
            if (obj.name.ToUpper().Trim().Contains("UPGRADE DISK"))
            {
                if (transformObj.name == LOST_AND_FOUND_UPGRADE_DISK_TRANSFORM_NAME)
                {
                    UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_LOST_AND_FOUND).OnSpawn(spawnedObj);
                    return;
                }
                if (transformObj.name == MECHANARIUM_UPGRADE_DISK_TRANSFORM_NAME)
                {
                    UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_MECHANARIUM).OnSpawn(spawnedObj);
                    return;
                }
                try
                {    
                    int upgradeDiskId = Int32.Parse(transformObj.name);
                    UpgradeDiskManager.GetUpgradeDisk(upgradeDiskId).OnSpawn(spawnedObj);
                }
                catch
                {
                    Logging.LogError($"Could not parse the string: '{transformObj.name}' into an upgrade disk ID");
                }
            }
            // Check for trunk spawn, and track it.
            if (obj.name.ToLower().Trim().Contains("trunk") && ModInstance.TrunkManager.CheckingForTrunkSpawn && !ModInstance.TrunkManager.TrunkSpawned)
            {
                Logging.Log("Trunk Spawned", "Trunks");
                ModInstance.TrunkManager.TrunkSpawned = true;
            }
        }

        /// <summary>
        ///     Triggers whenever an item is Traded at the Trading Post
        /// </summary>
        /// <param name="OfferedItem">The GameObject of the item that was traded for.</param>
        /// <param name="Icon">The GameObject of the inventory item for the item that was traded for.</param>
        public static void OnItemTraded(GameObject OfferedItem, GameObject Icon)
        {
            if (OfferedItem != null)
            {
                string itemName = OfferedItem.name;
                Logging.Log($"Traded for {itemName}", "Trades");
                GameObject InventoryGO = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory");
                PlayMakerArrayListProxy InventoryIcons = InventoryGO.GetArrayListProxy("Inventory Icons");
                if (itemName.Contains("UPGRADE DISK"))
                {
                    if (ArchipelagoOptions.UpgradeDiskSanity)
                    {
                        UpgradeDiskTriggers.OnUpgradeDiskTraded();
                    }
                    else
                    {
                        if (Icon != null && InventoryIcons != null)
                        {
                            InventoryIcons.Add(Icon, "GameObject");
                        }
                    }
                }
                else
                {
                    GameUniqueItem Item = GameItemManager.GetInstance().GetGameUniqueItem(itemName);

                    if (Item != null)
                    {
                        if (Item.IsUnlocked)
                        {

                            if (Icon != null && InventoryIcons != null)
                            {
                                GameItemManager.PickedUp.AddIfUnique(OfferedItem);
                                InventoryIcons.Add(Icon, "GameObject");
                                GameItemManager.PreSpawn.RemoveIfExists(itemName);
                            }
                        }
                        else
                        {
                            GameItemManager.PickedUp.RemoveIfExists(itemName);
                            GameItemManager.PreSpawn.AddIfUnique(OfferedItem);
                        }
                        if (!Item.HasBeenFound)
                        {
                            Item.HasBeenFound = true;
                            ModInstance.QueueManager.AddLocationToQueue($"First Pickup - {Item.Name.ToTitleCase()}");
                            Item.RemoveUniqueItemAPSwirly();
                        }
                    }
                }
            }
        }

        /// <summary>
        ///     Triggers after a Unique Item has been picked up.
        /// </summary>
        /// <param name="Item">the Unique Item of the item that was picked up.</param>
        public static void OnAfterItemPickup(GameUniqueItem Item) {
            if (!Item.HasBeenFound)
            {
                Item.HasBeenFound = true;
                Item.RemoveUniqueItemAPSwirly();
                Item.DeleteAllSwirlies();
                // Cabinet Key fixes.
                if (Item.Name == ITEM.CABINET_KEY_PATIO)
                {
                    ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Patio");
                }
                else if (Item.Name == ITEM.CABINET_KEY_LAUNDRY)
                {
                    ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Laundry Room");
                }
                else if (Item.Name == ITEM.CABINET_KEY_TUNNEL)
                {
                    ModInstance.QueueManager.AddLocationToQueue("First Pickup - File Cabinet Key - Tunnel Area Past Crates");
                }
                else
                {
                    ModInstance.QueueManager.AddLocationToQueue($"First Pickup - {Item.Name.ToTitleCase()}");
                }
            }
        }

        /// <summary>
        ///     Triggers before a Unique Item has been picked up.
        /// </summary>
        /// <param name="Item">the Unique Item of the item that was picked up.</param>
        public static void OnBeforeItemPickup(GameUniqueItem Item) {
            // Handle the rare case of the item being spawned and the unlock for that item arriving before it has been picked up.
            if (Item.IsUnlocked)
            {
                // Re-enable the logic that adds the item to inventory. (Will not cause issues if already enabled).
                FsmState state = GameItemManager.GetPickupState(Item.Name);
                if (state != null)
                {
                    state.EnableActionsOfType<ArrayListAdd>();
                }
            }
            Item.HasBeenFound = true;
        }

        /// <summary>
        ///     Triggers on a Unique Item being bought.
        /// </summary>
        /// <param name="Item">the Unique Item of the item that was picked up.</param>
        public static void OnItemBought(GameUniqueItem Item) {
            if (!Item.HasBeenFound)
            {
                Item.HasBeenFound = true;
                Item.RemoveUniqueItemAPSwirly();
                
                ModInstance.QueueManager.AddLocationToQueue($"First Pickup - {Item.Name.ToTitleCase()}");
            }
            Item.HasBeenFound = true;
        }

        /// <summary>
        ///     Triggers on a Unique Item being dug up.
        /// </summary>
        /// <param name="Item">the Unique Item of the item that was picked up.</param>
        public static void OnItemDugUp(GameUniqueItem Item) {
            if (!Item.HasBeenFound && !Item.IsUnlocked)
            {
                Item.HasBeenFound = true;
                Item.RemoveUniqueItemAPSwirly();
                ModInstance.QueueManager.AddLocationToQueue($"First Pickup - {Item.Name.ToTitleCase()}");
            }
        }

    }
}
