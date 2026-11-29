using BluePrinceArchipelago.Utils;
using System.Collections.Generic;

using UnityEngine;

namespace BluePrinceArchipelago.Items
{
    /// <summary>
    ///     A manager for common operations associated with Unique Items.
    /// </summary>
    public static class UpgradeDiskManager
    {
        private static readonly Dictionary<string, UpgradeDisk> _upgradeDisks = new()
        {
            {ITEM.UPGRADE_DISK_ARCHIVES, new UpgradeDisk(ITEM.UPGRADE_DISK_ARCHIVES)},
            {ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE, new UpgradeDisk(ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE)},
            {ITEM.UPGRADE_DISK_TOMB, new UpgradeDisk(ITEM.UPGRADE_DISK_TOMB)},
            {ITEM.UPGRADE_DISK_COMMISSARY, new UpgradeDisk(ITEM.UPGRADE_DISK_COMMISSARY)},
            {ITEM.UPGRADE_DISK_FOUNDATION, new UpgradeDisk(ITEM.UPGRADE_DISK_FOUNDATION)},
            {ITEM.UPGRADE_DISK_FREEZER, new UpgradeDisk(ITEM.UPGRADE_DISK_FREEZER)},
            {ITEM.UPGRADE_DISK_GARAGE, new UpgradeDisk(ITEM.UPGRADE_DISK_GARAGE)},
            {ITEM.UPGRADE_DISK_GREAT_HALL, new UpgradeDisk(ITEM.UPGRADE_DISK_GREAT_HALL)},
            {ITEM.UPGRADE_DISK_LOST_AND_FOUND, new UpgradeDisk(ITEM.UPGRADE_DISK_LOST_AND_FOUND)},
            {ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER, new UpgradeDisk(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER)},
            {ITEM.UPGRADE_DISK_MECHANARIUM, new UpgradeDisk(ITEM.UPGRADE_DISK_MECHANARIUM)},
            {ITEM.UPGRADE_DISK_MORNING_ROOM, new UpgradeDisk(ITEM.UPGRADE_DISK_MORNING_ROOM)},
            {ITEM.UPGRADE_DISK_OFFICE, new UpgradeDisk(ITEM.UPGRADE_DISK_OFFICE)},
            {ITEM.UPGRADE_DISK_TRADING_POST_TRADE, new UpgradeDisk(ITEM.UPGRADE_DISK_TRADING_POST_TRADE)},
            {ITEM.UPGRADE_DISK_VAULT, new UpgradeDisk(ITEM.UPGRADE_DISK_VAULT)},
            {ITEM.UPGRADE_DISK_ABANDONED_MINE, new UpgradeDisk(ITEM.UPGRADE_DISK_ABANDONED_MINE)},
        };

        public static UpgradeDisk GetUpgradeDisk(string name)
        {
            return _upgradeDisks[name];
        }

        public static UpgradeDisk GetUpgradeDisk(int id)
        {
            foreach (UpgradeDisk disk in _upgradeDisks.Values)
            {
                if (disk.Id == id)
                {
                    return disk;
                }
            }
            return null;
        }

        public static UpgradeDisk GetUpgradeDiskByRoomName(string roomName)
        {
            foreach (UpgradeDisk disk in _upgradeDisks.Values)
            {
                if (disk.RoomName == roomName)
                {
                    return disk;
                }
            }
            return null;
        }

        public static List<string> GetUpgradeDisksFound()
        {
            List<string> upgradeDiskFoundNames = [];
            foreach (KeyValuePair<string, UpgradeDisk> item in _upgradeDisks)
            {
                if (item.Value.Found)
                {
                    upgradeDiskFoundNames.Add(item.Key);
                }
            }
            return upgradeDiskFoundNames;
        }

        public static List<string> GetUpgradeDisksUsed()
        {
            List<string> upgradeDiskUsedNames = [];
            foreach (KeyValuePair<string, UpgradeDisk> item in _upgradeDisks)
            {
                if (item.Value.Used)
                {
                    upgradeDiskUsedNames.Add(item.Key);
                }
            }
            return upgradeDiskUsedNames;
        }

        public static void UpdateUpgradeDisksFound(List<string> upgradeDiskNames)
        {
            Logging.Log($"Updating {upgradeDiskNames.Count} upgrade disk(s) to found");
            foreach (string upgradeDiskName in upgradeDiskNames)
            {
                GetUpgradeDisk("UPGRADE DISK " + upgradeDiskName).SetUpgradeDiskToFoundState();
            }
        }

        public static void UpdateUpgradeDisksUsed(List<string> upgradeDiskNames)
        {
            Logging.Log($"Updating {upgradeDiskNames.Count} upgrade disk(s) to used");
            foreach (string upgradeDiskName in upgradeDiskNames)
            {
                GetUpgradeDisk("UPGRADE DISK " + upgradeDiskName).SetUpgradeDiskToUsedState();
            }
        }

        public static void StartOfDay()
        {
            Logging.LogWarning("Disks - Start of Day");
            foreach (UpgradeDisk disk in _upgradeDisks.Values)
            {
                disk.StartOfDay();
            }

        }

        /// <summary>
        ///     Replaces upgrade disks with their AP version (if applicable).
        /// </summary>
        public static void ReplaceUpgradeDisksWithAP()
        {
            GameObject prefab = ModInstance.Prefabs.GetChild("UPGRADE DISK");
            if (prefab == null)
            {
                return;
            }
            AddUpgradeDiskSwirlies(prefab);
            ReplaceUpgradeDisksNotifications();
        }

        private static void AddUpgradeDiskSwirlies(GameObject prefab)
        {
            foreach (UpgradeDisk disk in _upgradeDisks.Values)
            {
                disk.AddSwirlyEffect(prefab);
            }
        }

        /// <summary>
        ///     Replaces the You Found and You bought Message for the Upgrade disk with the Commissary Message. Will Replace the others programmatically. 
        /// </summary>
        public static void ReplaceUpgradeDisksNotifications()
        {
            foreach (UpgradeDisk disk in _upgradeDisks.Values)
            {
                disk.ReplaceUpgradeDiskNotifications();
            }
        }
    }
}