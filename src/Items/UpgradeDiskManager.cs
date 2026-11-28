using Archipelago.MultiClient.Net.Models;
using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
#if Bep
using TMPro;
#endif
#if ML
using Il2CppTMPro;
#endif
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
            for (int i = 1; i < 17; i++)
            {
                GameObject spawnObj;
                // Get the APswirly Component of the Prefab and reparent it to the spawn prefab.
                if (i < 10)
                {
                    spawnObj = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)00{i}")?.gameObject;
                }
                else
                {
                    spawnObj = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)0{i}")?.gameObject;
                }
                if (spawnObj == null)
                {
                    continue;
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

            ReplaceUpgradeDiskNotifications();
        }

        /// <summary>
        ///     Replaces the You Found and You bought Message for the Upgrade disk with the Commissary Message. Will Replace the others programmatically. 
        /// </summary>
        public static void ReplaceUpgradeDiskNotifications()
        {
            int j = 0;
            GameObject item = null;
            foreach (string location in UpgradeDisks.ItemNames)
            {
                j++;
                // Skips Trading Post Trade Disk, which has no normal pickup location.
                if (j == 14)
                {
                    continue;
                }
                if (j < 10)
                {
                    item = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)00{j}")?.gameObject;
                }
                else
                {
                    item = GameObject.Find($"__SYSTEM/Pickup Spawn Pools/UPGRADE DISK(Clone)0{j}")?.gameObject;
                }
                string scoutname = $"Upgrade Disk - {location.Replace("LADYSHIPS", "LADYSHIP\'s").Replace("AND ", "& ").Replace("FOUNDATION", "THE FOUNDATION").ToTitleCase()}";
                GameObject You___Message = GameObject.Find("UI OVERLAY CAM/You Found Text/You Found Upgrade Disk - " + location.ToTitleCase());
                if (location.ToTitleCase() == "Commissary")
                {
                    You___Message = GameObject.Find("UI OVERLAY CAM/You Found Text/You Bought Upgrade Disk - " + location.ToTitleCase());
                }
                if (You___Message == null)
                {
                    Logging.LogWarning($"Unable to find You___ Notification for {scoutname.ToTitleCase()}");
                    continue;
                }

                Transform itemModel = You___Message.transform.FindRecursive("Floppy Disk", true);
                if (itemModel == null)
                {
                    Logging.LogWarning($"Unable to find the item model for Upgrade Disk - {location.ToTitleCase()}");
                    continue;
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
                    Logging.LogWarning($"Unable to scout location for Upgrade Disk - {location.ToTitleCase()}");
                    continue;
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
        }
    }
}