using Archipelago.MultiClient.Net.Models;
using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Rooms.RoomHandlers;
using System.Collections.Generic;

namespace BluePrinceArchipelago.Items
{

    /// <summary>
    ///     The Manager for the Items the mod manages. 
    /// </summary>
    public static class ArchipelagoItemManager
    {
        private static readonly List<ArchipelagoItem> _permanentItemList = [];
        private static readonly List<ArchipelagoUniqueItem> _uniqueItemList = [];
        private static readonly List<ArchipelagoItem> _junkItemList = [];
        private static readonly List<ArchipelagoItem> _trapList = [];
        private static readonly List<PermanentUnlock> _permanentUnlockList = [];
        private static readonly Dictionary<string, ArchipelagoItem> _itemDict = []; //Item name is the key, the type of item is the value.



        /// <summary>
        ///     Adds a Unique item to the Unique item list if it's not already tracked.
        /// </summary>
        /// <param name="itemToAdd">The item to add.</param>
        private static void AddItem(ArchipelagoUniqueItem itemToAdd)
        {
            foreach (ArchipelagoUniqueItem item in _uniqueItemList)
            {
                if (item.Name == itemToAdd.Name)
                {
                    Logging.LogWarning($"Item {itemToAdd.Name} already added, can't add multiple copies of unique items.");
                    return;
                }
            }
            _itemDict[itemToAdd.Name] = itemToAdd;
            _uniqueItemList.Add(itemToAdd);
        }

        /// <summary>
        ///     Adds a Resource Item to the junk item list.
        /// </summary>
        /// <param name="itemToAdd">The junk item to add.</param>
        private static void AddItem(ArchipelagoItem itemToAdd)
        {
            if (itemToAdd.IsPermanent())
            {
                AddItemInList(itemToAdd, _permanentItemList);
                return;
            }
            if (itemToAdd.IsTrap())
            {
                AddItemInList(itemToAdd, _trapList);
                return;
            }
            AddItemInList(itemToAdd, _junkItemList);
        }

        private static void AddItem(PermanentUnlock itemToAdd)
        {
            foreach (PermanentUnlock item in _permanentUnlockList)
            {
                if (item.Name == itemToAdd.Name)
                {
                    Logging.LogWarning($"Item {itemToAdd.Name} already added, can't add multiple copies of permanent unlocks.");
                    return;
                }
            }
            _itemDict[itemToAdd.Name] = itemToAdd;
            _permanentUnlockList.Add(itemToAdd);
        }

        public static ArchipelagoItem GetItem(string name)
        {
            if (!IsValidItemName(name))
            {
                throw new KeyNotFoundException($"Could not find archipelago item {name}");
            }
            return _itemDict[name];
        }

        /// <summary>
        ///     Gets a UniqueItem.
        ///     Not case sensitive.
        /// </summary>
        /// <param name="name">The name of the unique item to find.</param>
        /// <returns>The UniqueItem or null if not found.</returns>
        public static ArchipelagoUniqueItem GetUniqueItem(string name)
        {
            return FindItemInList(name, _uniqueItemList);
        }

        /// <summary>
        ///     Gets a JunkItem.
        ///     Not case sensitive.
        /// </summary>
        /// <param name="name">The name of the junk item to find.</param>
        /// <returns>The JunkItem or null if not found.</returns>
        public static ArchipelagoItem GetJunkItem(string name)
        {
            return FindItemInList(name, _junkItemList);
        }

        /// <summary>
        ///     Gets a PermanentItem.
        ///     Not case sensitive.
        /// </summary>
        /// <param name="name">The name of the permanent item to find.</param>
        /// <returns>The PermanentItem or null if not found.</returns>
        public static ArchipelagoItem GetPermanentItem(string name)
        {
            return FindItemInList(name, _permanentItemList);
        }

        internal static PermanentUnlock GetPermanentUnlock(string itemName)
        {
            return FindItemInList(itemName, _permanentUnlockList);
        }

        /// <summary>
        ///     Gets a trap by name
        /// </summary>
        /// <param name="name">The name of the trap to find.</param>
        /// <returns>The trap if it exists, or null if it doesn't.</returns>
        public static ArchipelagoItem GetTrap(string name)
        {
            return FindItemInList(name, _trapList);
        }

        /// <summary>
        ///     Gets the type of the item based on it's name.
        /// </summary>
        /// <param name="itemName">The name of the item.</param>
        /// <returns>The type of the item as a string.</returns>
        public static string GetItemType(string itemName)
        {
            ArchipelagoItem item = GetItem(itemName);
            if (item.IsUnique())
            {
                return "Unique";
            }
            if (item.IsTrap())
            {
                return "Trap";
            }
            if (item.IsPermanent())
            {
                return "Permanent";
            }
            return "Junk";
        }

        public static bool IsValidItemName(string itemName)
        {
            return _itemDict.ContainsKey(itemName);
        }

        /// <summary>
        ///     Triggers recieving an item check.
        /// </summary>
        /// <param name="itemInfo">The ItemInfo of the received item.</param>
        /// <param name="giveItem">Whether the item should be given to the player. Set to false when just rebuilding states.</param>
        public static void OnItemCheckReceived(ItemInfo itemInfo, bool giveItem = true)
        {
            Logging.Log(itemInfo.ItemName);
            ArchipelagoItem archipelagoItem = GetItem(itemInfo.ItemName);
            archipelagoItem.IsUnlocked = true;
            if (archipelagoItem.IsPermanent())
            {
                archipelagoItem.StackItem();
                return;
            }
            if (giveItem)
            {
                archipelagoItem.AddToWorld();
            }
        }

        public static void RegisterItems()
        {
            GameItemManager.GetInstance().RegisterItems();
            //Unique Items
            //  Keys
            AddItem(new ArchipelagoUniqueItem(ITEM.CAR_KEYS, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.KEYCARD, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.SILVER_KEY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.KEY_8, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.BASEMENT_KEY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.VAULT_KEY_149, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.VAULT_KEY_233, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.VAULT_KEY_304, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.VAULT_KEY_370, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.DIARY_KEY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.PRISM_KEY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.KEY_OF_ARIES, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.SECRET_GARDEN_KEY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.MICROCHIP_SMALL, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.MICROCHIP_MIDDLE_SIZED, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.MICROCHIP_LARGE, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.CABINET_KEY_PATIO, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.CABINET_KEY_LAUNDRY, ItemSanityType.Key));
            AddItem(new ArchipelagoUniqueItem(ITEM.CABINET_KEY_TUNNEL, ItemSanityType.Key));

            //  Standard Items     
            AddItem(new ArchipelagoUniqueItem(ITEM.BATTERY_PACK, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.BROKEN_LEVER, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.MAGNIFYING_GLASS, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.METAL_DETECTOR, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.SHOVEL, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.SLEDGE_HAMMER, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.TELESCOPE, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.RUNNING_SHOES, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.SALT_SHAKER, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.SLEEPING_MASK, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.COIN_PURSE, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.COUPON_BOOK, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.LOCK_PICK_KIT, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.LUCKY_RABBITS_FOOT, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.TREASURE_MAP, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.STOPWATCH, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.REPELLENT, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.WATERING_CAN, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.LUNCH_BOX, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.CURSED_EFFIGY, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.CROWN, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.PAPER_CROWN, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.GEAR_WRENCH, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.COMPASS, ItemSanityType.Standard));
            AddItem(new ArchipelagoUniqueItem(ITEM.HALL_PASS, ItemSanityType.Standard));

            // Workshop Items
            AddItem(new ArchipelagoUniqueItem(ITEM.ELECTROMAGNET, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.LUCKY_PURSE, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.PICK_SOUND_AMPLIFIER, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.BURNING_GLASS, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.DETECTOR_SHOVEL, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.DOWSING_ROD, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.JACK_HAMMER, ItemSanityType.Workshop));
            AddItem(new ArchipelagoUniqueItem(ITEM.POWER_HAMMER, ItemSanityType.Workshop));

            // Showroom            
            AddItem(new ArchipelagoUniqueItem(ITEM.CHRONOGRAPH, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.EMERALD_BRACELET, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.MASTER_KEY, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.MOON_PENDANT, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.ORNATE_COMPASS, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.SILVER_SPOON, ItemSanityType.SpecialShop));

            // Armory
            AddItem(new ArchipelagoUniqueItem(ITEM.MORNING_STAR, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.THE_AXE, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.KNIGHTS_SHIELD, ItemSanityType.SpecialShop));
            AddItem(new ArchipelagoUniqueItem(ITEM.TORCH, ItemSanityType.SpecialShop));

            //Upgrade Disks
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_ARCHIVES, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_ARCHIVES)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_TOMB, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_TOMB)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_COMMISSARY, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_COMMISSARY)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_FOUNDATION, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_FOUNDATION)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_FREEZER, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_FREEZER)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_GARAGE, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_GARAGE)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_GREAT_HALL, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_GREAT_HALL)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_LOST_AND_FOUND, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_LOST_AND_FOUND)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_MECHANARIUM, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_MECHANARIUM)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_MORNING_ROOM, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_MORNING_ROOM)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_OFFICE, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_OFFICE)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_TRADING_POST_TRADE, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_TRADING_POST_TRADE)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_VAULT, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_VAULT)));
            AddItem(new ArchipelagoUniqueItem(ITEM.UPGRADE_DISK_ABANDONED_MINE, ItemSanityType.UpgradeDisk, UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_ABANDONED_MINE)));

            //TODO : Sanctum Keys

            // Permanent Unlocks
            AddItem(new AppleOrchard("Apple Orchard", ["Orchard Gate"]));
            AddItem(new WestGatePath("West Gate Path", ["West Gate"]));
            AddItem(new BlackBridgeGrotto("Blackbridge Grotto", ["Laboratory Puzzle"]));
            AddItem(new GemstoneCaverns("Gemstone Caverns", ["VAC Controls"]));
            AddItem(new SatelliteDish("Satellite Dish", ["Scorch Sundial"]));
            AddItem(new AriesCourtSacredHour("Aries Court Sacred Hour", ["First Draft - Observatory"]));
            AddItem(new ClockTowerSacredHour("Clock Tower Sacred Hour"));

            // Permanent Items
            AddItem(new ResourceItem("1 Permanent Dice", "Dice", 1, true));
            AddItem(new ResourceItem("2 Permanent Dice", "Dice", 2, true));
            AddItem(new ResourceItem("1 Permanent Keys", "Keys", 1, true));
            AddItem(new ResourceItem("2 Permanent Keys", "Keys", 2, true));
            AddItem(new ResourceItem("1 Permanent Steps", "Steps", 1, true));
            AddItem(new ResourceItem("2 Permanent Steps", "Steps", 2, true));
            AddItem(new ResourceItem("5 Permanent Steps", "Steps", 5, true));
            AddItem(new ResourceItem("10 Permanent Steps", "Steps", 10, true));
            AddItem(new ResourceItem("1 Permanent Gems", "Gems", 1, true));
            AddItem(new ResourceItem("2 Permanent Gems", "Gems", 2, true));
            AddItem(new ResourceItem("1 Permanent Luck", "Luck", 1, true));
            AddItem(new ResourceItem("2 Permanent Luck", "Luck", 2, true));

            // Junk Items
            AddItem(new ResourceItem("1 Allowance", "Allowance", 1));
            AddItem(new ResourceItem("2 Allowance", "Allowance", 2));
            AddItem(new ResourceItem("1 Stars", "Stars", 1));
            AddItem(new ResourceItem("2 Stars", "Stars", 2));
            AddItem(new ResourceItem("5 Stars", "Stars", 5));
            AddItem(new ResourceItem("Dug Up Nothing", "Nothing", 1));
            AddItem(new ResourceItem("1 Gold", "Gold", 1));
            AddItem(new ResourceItem("2 Gold", "Gold", 2));
            AddItem(new ResourceItem("5 Gold", "Gold", 5));
            AddItem(new ResourceItem("1 Dice", "Dice", 1));
            AddItem(new ResourceItem("2 Dice", "Dice", 2));
            AddItem(new ResourceItem("4 Dice", "Dice", 4));
            AddItem(new ResourceItem("1 Gems", "Gems", 1));
            AddItem(new ResourceItem("2 Gems", "Gems", 2));
            AddItem(new ResourceItem("1 Keys", "Keys", 1));
            AddItem(new ResourceItem("2 Keys", "Keys", 2));
            AddItem(new ResourceItem("3 Keys", "Keys", 3));
            AddItem(new ResourceItem("1 Steps", "Steps", 1));
            AddItem(new ResourceItem("2 Steps", "Steps", 2));
            AddItem(new ResourceItem("5 Steps", "Steps", 5));

            // Traps
            AddItem(new ResourceItem("Trap Take Steps 1", "Steps", -1));
            AddItem(new ResourceItem("Trap Take Steps 2", "Steps", -2));
            AddItem(new ResourceItem("Trap Take Steps 5", "Steps", -5));
            AddItem(new ResourceItem("Trap Take Stars 1", "Stars", -1));
            AddItem(new ResourceItem("Trap Take Stars 2", "Stars", -2));
            AddItem(new ResourceItem("Trap Take Stars 5", "Stars", -5));
            AddItem(new SetTrap("Trap Set Steps 1", "Steps", 1));
            AddItem(new SetTrap("Trap Set Steps 10", "Steps", 10));
            AddItem(new EndOfDayTrap("Trap End Day"));
            AddItem(new FreezeTrap("Trap Freeze Items"));
            AddItem(new LoseItemTrap("Trap Lose Item"));
            AddItem(new AlzaraTrap("Trap Alzara"));
        }

        internal static void GivePermanentItems()
        {
            foreach (ArchipelagoItem item in _permanentItemList)
            {
                item.AddToWorld();
            }
        }

        private static T FindItemInList<T>(string itemName, List<T> itemList) where T : ArchipelagoItem
        {
            foreach (T listItem in itemList)
            {
                if (itemName.ToLower() == listItem.Name.ToLower())
                {
                    return listItem;
                }
            }
            return null;
        }

        private static ArchipelagoItem FindItemInList(ArchipelagoItem item, List<ArchipelagoItem> list)
        {
            return FindItemInList(item.Name, list);
        }

        private static void AddItemInList(ArchipelagoItem itemToAdd, List<ArchipelagoItem> list)
        {
            ArchipelagoItem itemInList = FindItemInList(itemToAdd, list);
            if (itemInList == null)
            {
                list.Add(itemToAdd);
                _itemDict[itemToAdd.Name] = itemToAdd;
                return;
            }
            itemInList.StackItem();
        }

        public static void OnDayStart()
        {
            RoomHandler.OnDayStart();
            ArchipelagoClient.LocationManager.OnDayStart();
            foreach (PermanentUnlock item in _permanentUnlockList)
            {
                if (item.IsUnlocked)
                {
                    item.AddToWorld();
                } 
                else
                {
                    item.PreventDefault();
                }
            }
        }
    }
}
