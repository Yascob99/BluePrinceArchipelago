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
        private static readonly Dictionary<string, UpgradeDisksGameItem> _upgradeDisks = new()
        {
            {ITEM.UPGRADE_DISK_ARCHIVES, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_ARCHIVES)},
            {ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_TRADING_POST_DYNAMITE)},
            {ITEM.UPGRADE_DISK_TOMB, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_TOMB)},
            {ITEM.UPGRADE_DISK_COMMISSARY, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_COMMISSARY)},
            {ITEM.UPGRADE_DISK_FOUNDATION, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_FOUNDATION)},
            {ITEM.UPGRADE_DISK_FREEZER, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_FREEZER)},
            {ITEM.UPGRADE_DISK_GARAGE, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_GARAGE)},
            {ITEM.UPGRADE_DISK_GREAT_HALL, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_GREAT_HALL)},
            {ITEM.UPGRADE_DISK_LOST_AND_FOUND, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_LOST_AND_FOUND)},
            {ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER)},
            {ITEM.UPGRADE_DISK_MECHANARIUM, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_MECHANARIUM)},
            {ITEM.UPGRADE_DISK_MORNING_ROOM, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_MORNING_ROOM)},
            {ITEM.UPGRADE_DISK_OFFICE, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_OFFICE)},
            {ITEM.UPGRADE_DISK_TRADING_POST_TRADE, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_TRADING_POST_TRADE)},
            {ITEM.UPGRADE_DISK_VAULT, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_VAULT)},
            {ITEM.UPGRADE_DISK_ABANDONED_MINE, new UpgradeDisksGameItem(ITEM.UPGRADE_DISK_ABANDONED_MINE)},
        };

        public static UpgradeDisksGameItem GetUpgradeDisk(string name)
        {
            return _upgradeDisks[name];
        }

        public static UpgradeDisksGameItem GetUpgradeDisk(int id)
        {
            foreach (UpgradeDisksGameItem disk in _upgradeDisks.Values)
            {
                if (disk.Id == id)
                {
                    return disk;
                }
            }
            return null;
        }

        public static UpgradeDisksGameItem GetUpgradeDiskByRoomName(string roomName)
        {
            foreach (UpgradeDisksGameItem disk in _upgradeDisks.Values)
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
            foreach (KeyValuePair<string, UpgradeDisksGameItem> item in _upgradeDisks)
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
            foreach (KeyValuePair<string, UpgradeDisksGameItem> item in _upgradeDisks)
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
            foreach (string upgradeDiskName in upgradeDiskNames)
            {
                GetUpgradeDisk(upgradeDiskName).Found = true;
            }
        }

        public static void UpdateUpgradeDisksUsed(List<string> upgradeDiskNames)
        {
            foreach (string upgradeDiskName in upgradeDiskNames)
            {
                GetUpgradeDisk(upgradeDiskName).Used = true;
            }
        }

        public static void StartOfDay()
        {
            foreach (UpgradeDisksGameItem disk in _upgradeDisks.Values)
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
            foreach (UpgradeDisksGameItem disk in _upgradeDisks.Values)
            {
                disk.AddSwirlyEffect(prefab);
            }
        }

        /// <summary>
        ///     Replaces the You Found and You bought Message for the Upgrade disk with the Commissary Message. Will Replace the others programmatically. 
        /// </summary>
        public static void ReplaceUpgradeDisksNotifications()
        {
            foreach (UpgradeDisksGameItem disk in _upgradeDisks.Values)
            {
                disk.ReplaceUpgradeDiskNotifications();
            }
        }
    }
}