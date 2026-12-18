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
    public interface IGameItem : IObtainable, ISwirlable, INotifiable
    {
        // TODO: Life cycle
        /*
        public void OnSpawn();

        public void OnFind();

        public void OnTrade();

        public void OnUsed();

        public void StartOfDay();

        public void EndOfDay();
        */
    }

    public interface ISwirlable
    {
        public void AddSwirly(GameObject gameInstance);

        public void RemoveAllSwirlies();
    }

    public interface INotifiable
    {
        public void ReplaceNotifications(GameObject gameInstance);
    }

    public abstract class GameItem : IGameItem
    {
		protected readonly string _name;
		public string Name { get { return _name; } }

		protected bool _received = false;
        public bool IsUnlocked { get { return _received; } }

        protected bool _found = false;
        public bool Found
        {
            get { return _found; }
            set
            {
                if (_found && !value)
                {
                    Logging.LogError($"Error trying to set unfound {_name} that has already been found");
                    return;
                }
                _found = value;
                OnFindHook();
            }
        }

        protected GameObject _inventoryGameObject;

        private readonly List<GameObject> _gameObjectInstancesWithSwirly = [];

        public GameItem(string name, GameObject inventoryGameObject)
        {
            _name = name;
            _inventoryGameObject = inventoryGameObject;
		}


        public void Received()
        {
            _received = true;
        }

        public abstract void AddToWorld();

        /// <summary>
        ///     Preserve normal behavior for the item.
        /// </summary>
        internal void NotInMultiworld(bool doesSendLocation = false)
        {
            Received();
            if (!doesSendLocation)
            {
                _found = true;
            }
        }

        protected virtual void OnFindHook() {}

        public void AddSwirly()
        {
            throw new System.NotImplementedException();
        }

        private void RegisterSwirlyGameInstance(GameObject gameInstance)
        {
            _gameObjectInstancesWithSwirly.Add(gameInstance);
        }

        public void RemoveAllSwirlies()
        {
            foreach (GameObject gameInstance in _gameObjectInstancesWithSwirly)
            {
                if (gameInstance == null)
                {
                    Logging.LogError($"Game instance is null for {_name}", "ITEM");
                    continue;
                }
                GameObject swirlyEffect = gameInstance.GetChild("AP Swirlie");
                if (swirlyEffect == null)
                {
                    Logging.LogError($"Swirly effect not found for item {_name} and object {gameInstance.name}", "ITEM");
                    continue;
                }
                GameObject.Destroy(swirlyEffect);
            }
            _gameObjectInstancesWithSwirly.Clear();
        }

        /// <summary>
        ///     Add the swirly effect on an item and replace its pickup notification with the AP item collected.
        /// </summary>
        /// <param name="gameInstance">In-game object to add the swirly effect on.</param>
        public void AddSwirly(GameObject gameInstance)
        {
            if (gameInstance == null)
            {
                Logging.LogWarning($"Error finding game object for {_name}.");
                return;
            }
            if (SwirlyAlreadyPlaced(gameInstance))
            {
                Logging.LogWarning($"{_name} swirly has already been placed on {gameInstance.GetPath()}.");
                return;
            }
            GameObject prefab = GetPrefab();
            if (prefab == null)
            {
                Logging.LogWarning($"Unable to find prefab for {_name}. Item is either unimplemented or not present in the assets.");
                return;
            }
            PlaceSwirlyOnGameInstance(gameInstance, prefab);
        }

        private void PlaceSwirlyOnGameInstance(GameObject gameInstance, GameObject prefab)
        {
            //Instantiate a copy of the game object at the location of the spawn pool game object.
            GameObject swirlyPrefabGameObject = GameObject.Instantiate(prefab, gameInstance.transform.position, gameInstance.transform.rotation);
            // Get the APswirly Component of the prefab
            GameObject swirlyGameObject = swirlyPrefabGameObject?.transform?.GetChild(0)?.gameObject;
            if (swirlyGameObject == null)
            {
                Logging.LogWarning($"Unable to find APSwirly for {_name}.");
                GameObject.Destroy(swirlyPrefabGameObject);
                return;
            }
            // Reparent the the AP Swirly to the Archipelago Mod GameObject.
            swirlyGameObject.transform.parent = gameInstance.transform;
            swirlyGameObject.layer = 10;
            RegisterSwirlyGameInstance(gameInstance);
            GameObject.Destroy(swirlyPrefabGameObject);
        }

        private GameObject GetPrefab()
        {
            string prefabName = ITEM.GetPrefabName(_name);
            GameObject prefab = ModInstance.Prefabs.GetChild(prefabName);
            return prefab;
        }

        private static bool SwirlyAlreadyPlaced(GameObject gameInstance)
        {
            return gameInstance.transform.FindChild("AP Swirlie") != null;
        }

        /// <summary>
        ///     Replaces an AP Item's notification with the appropriate item data and the UI model with the AP model.
        /// </summary>
        /// <param name="item">The GameObject of the item.</param>
        public void ReplaceNotifications(GameObject item)
        {
            List<Transform> FoundModels = [];
            string scoutname = _name;
            string youName = ITEM.GetYouFoundNotificationName(_name);
            GameObject You___Text = GameObject.Find("UI OVERLAY CAM/You Found Text")?.gameObject;
            if (You___Text == null)
            {
                Logging.LogWarning($"Unable to find the 'You Found Text' GameObject.");
                return;
            }
            for (int t = 0; t < You___Text.transform.childCount; t++)
            {
                Transform child = You___Text.transform.GetChild(t);
                // Tries to find all related You___Messages"
                if (!child.gameObject.name.Contains(youName) || CheckSimilar(_name, child))
                {
                    continue;
                }
                FoundModels.Add(child);
                Transform itemModel = child.FindRecursive(ITEM.GetItemModelInNotificationName(_name), true);
                if (itemModel == null)
                {
                    Logging.LogWarning($"Unable to find the item model for {_name.ToTitleCase()}");
                    continue;
                }


                // Make a clone of the original gameObject parented under the ModObject for easy editing/retreival later.
                /*
                GameObject clone = GameObject.Instantiate(child.gameObject, Plugin.ModObject.transform);
                clone.SetActive(false); //Make sure the clone is not visible.
                if (youName == "Cabinet Key 5")
                {
                    clone.name = _name.ToTitleCase();
                }
                else
                {
                    clone.name = child.name;//Make the name match the original so it can be replaced later.
                }
                */

                //Instantiate a the AP Object at the original's position
                GameObject APGO = GameObject.Instantiate(item, itemModel.position, itemModel.rotation, itemModel.parent);
                APGO.transform.localScale = itemModel.localScale;
                APGO.name = itemModel.name;
                itemModel.gameObject.DestroyAllChildren();
                APGO.MoveChildrenTo(itemModel.gameObject);
                GameObject.Destroy(APGO);

                //Import the template Text Prefab.  
                GameObject textPrefab = ModInstance.Prefabs.GetChild("You Found Text Template");
                long locationid = Plugin.ArchipelagoClient.GetLocationFromName($"First Pickup - {scoutname.ToTitleCase()}");
                // Get the location ID of our first pickup.
                if (scoutname == ITEM.CABINET_KEY_PATIO)
                {
                    locationid = Plugin.ArchipelagoClient.GetLocationFromName("First Pickup - File Cabinet Key - Patio");
                }
                else if (scoutname == ITEM.CABINET_KEY_LAUNDRY)
                {
                    locationid = Plugin.ArchipelagoClient.GetLocationFromName("First Pickup - File Cabinet Key - Laundry Room");
                }
                else if (scoutname == ITEM.CABINET_KEY_TUNNEL)
                {
                    locationid = Plugin.ArchipelagoClient.GetLocationFromName("First Pickup - File Cabinet Key - Tunnel Area Past Crates");
                }
                // Find the the details of the item that will be sent on pickup.
                ScoutedItemInfo scout = null;
                if (locationid != -1)
                {
                    if (ArchipelagoClient.ServerData.LocationItemMap.ContainsKey(locationid))
                    {
                        scout = ArchipelagoClient.ServerData.LocationItemMap[locationid];
                    }
                }
                // Get the variables for creating our custom pickup message.
                string playerName = scout?.Player?.Name ?? "";
                //Check if item is being used.
                if (playerName == "")
                {
                    Logging.LogError($"Scouted player name is empty for {_name}");
                    continue;
                }
                string scoutItemName = scout?.ItemName ?? "";

                //TODO add logic for the descriptions to be different based on item importance.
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
                Transform textObjects = GameObject.Find($"UI OVERLAY CAM/You Found Text/{child.name}/Text/GameObject")?.transform;
                // Fix for an error in the Prism Key You Bought (and potentially others);
                if (textObjects == null)
                {
                    textObjects = GameObject.Find($"UI OVERLAY CAM/You Found Text/{child.name}/GameObject")?.transform;
                }

                GameObject textObject = GameObject.Instantiate(textPrefab, textObjects.position, textObjects.rotation);
                //Get rid of the original Text.
                Transform Prescription = textObject.transform.FindChild("Prescription");
                Transform Description = textObject.transform.FindChild($"Description (2)");
                List<GameObject> toDestroy = [];
                for (int i = 0; i < textObjects.transform.childCount; i++)
                {

                    Transform textChild = textObjects.gameObject.transform.GetChild(i);

                    if (!textChild.TryGetComponent<TextMeshPro>(out TextMeshPro text))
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

                                Transform FirstItemName = textChild;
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
            if (FoundModels.Count == 0)
                {
                    Logging.LogWarning($"Unable to find a 'You ___' notification for {_name}.");
                }
            
        }

        /// <summary>
        ///     Looks to see if the notification is for a similarly named item.
        /// </summary>
        /// <param name="itemName">Item name.</param>
        /// <param name="child">The item's child transform</param>
        /// <returns></returns>
        private static bool CheckSimilar(string itemName, Transform child)
        {

            if (itemName.ToLower() == "compass")
            {
                if (child.gameObject.name.Contains("Ornate Compass"))
                {
                    return true;
                }
            }
            else if (itemName.ToLower() == "crown")
            {
                if (child.gameObject.name.Contains("Paper Crown"))
                {
                    return true;
                }
            }
            return false;
        }
    }
}