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
    public interface IGameItem : IObtainable, ISwirlable, IReplaceableNotification, IStartOfDay, IEndOfDay
    {
        public void OnSpawn(GameObject spawnedObject);
        public void OnFind();
        public void OnTrade();
        public void OnUsed();
    }

    public interface ISwirlable
    {
        public void AddSwirly(GameObject gameInstance);
        public void RemoveAllSwirlies();
    }

    public interface IReplaceableNotification
    {
        public void ReplaceNotifications(GameObject gameInstance);
    }

    //TODO: Move to a dedicated file
    public interface IStartOfDay
    {
        public void StartOfDay();
    }

    //TODO: Move to a dedicated file
    public interface IEndOfDay
    {
        public void EndOfDay();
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

        protected virtual void OnFindHook() { }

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
        /// <param name="gameInstance">The GameObject of the item.</param>
        public void ReplaceNotifications(GameObject gameInstance)
        {
            bool foundModel = false;
            string youName = GetYouFoundName();
            GameObject youFoundText = GetYouFoundTextObject();
            if (youFoundText == null)
            {
                Logging.LogWarning($"Unable to find the 'You Found Text' GameObject.");
                return;
            }

            for (int t = 0; t < youFoundText.transform.childCount; t++)
            {
                Transform child = youFoundText.transform.GetChild(t);
                // Tries to find all related You___Messages"
                if (!IsCorrespondingYouFoundObject(youName, child))
                {
                    continue;
                }
                foundModel = true;

                bool itemModelFound = AddNotificationSwirly(gameInstance, child);
                if (!itemModelFound)
                {
                    return;
                }

                ScoutedItemInfo scout = ScoutLocationReward();
                if (scout == null)
                {
                    return;
                }

                string playerName = scout?.Player?.Name ?? "";
                if (playerName == "")
                {
                    Logging.LogError($"Scouted player name is empty for {_name}");
                    return;
                }

                bool flowControl = ReplaceNotificationText(child, scout, playerName);
                if (!flowControl)
                {
                    return;
                }
            }
            if (!foundModel)
            {
                Logging.LogWarning($"Unable to find a 'You ___' notification for {_name}.");
            }
        }

        private bool IsCorrespondingYouFoundObject(string youName, Transform child)
        {
            return child.gameObject.name.Contains(youName) && !CheckSimilar(_name, child);
        }

        private bool ReplaceNotificationText(Transform child, ScoutedItemInfo scout, string playerName)
        {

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
            Transform textObjects = GetTextObjectsFromYouFoundTransform(child);
            GameObject textPrefab = ImportTemplateTextPrefab();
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
            return true;
        }

        private static Transform GetTextObjectsFromYouFoundTransform(Transform child)
        {
            Transform textObjects = GameObject.Find($"UI OVERLAY CAM/You Found Text/{child.name}/Text/GameObject")?.transform;
            // Fix for an error in the Prism Key You Bought (and potentially others);
            if (textObjects == null)
            {
                textObjects = GameObject.Find($"UI OVERLAY CAM/You Found Text/{child.name}/GameObject")?.transform;
            }

            return textObjects;
        }

        private static GameObject ImportTemplateTextPrefab()
        {
            return ModInstance.Prefabs.GetChild("You Found Text Template");
        }

        private ScoutedItemInfo ScoutLocationReward()
        {
            string locationName = ITEM.GetLocationName(_name);
            ScoutedItemInfo scout = ArchipelagoClient.LocationManager.PeekLocationReward(locationName);
            if (scout == null)
            {
                Logging.LogWarning($"Item {_name} has no location or location has not been found: {locationName}");
            }
            return scout;
        }

        private bool AddNotificationSwirly(GameObject gameInstance, Transform child)
        {
            Transform itemModel = GetItemModelFromYouFoundTransform(child);
            if (itemModel == null)
            {
                Logging.LogError($"Unable to find the item model for {_name.ToTitleCase()}");
                return false;
            }

            //TODO : Can be this be part of the same method to add swirly?
            //Instantiate a the AP Object at the original's position
            GameObject APGO = GameObject.Instantiate(gameInstance, itemModel.position, itemModel.rotation, itemModel.parent);
            APGO.transform.localScale = itemModel.localScale;
            APGO.name = itemModel.name;
            itemModel.gameObject.DestroyAllChildren();
            APGO.MoveChildrenTo(itemModel.gameObject);
            GameObject.Destroy(APGO);
            return true;
        }

        private Transform GetItemModelFromYouFoundTransform(Transform child)
        {
            return child.FindRecursive(ITEM.GetItemModelInNotificationName(_name), true);
        }

        private static GameObject GetYouFoundTextObject()
        {
            return GameObject.Find("UI OVERLAY CAM/You Found Text")?.gameObject;
        }

        private string GetYouFoundName()
        {
            return ITEM.GetYouFoundNotificationName(_name);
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

        public abstract void OnSpawn(GameObject spawnedObject);
        public abstract void OnFind();
        public virtual void OnTrade() { }
        public virtual void OnUsed() { }
        public virtual void StartOfDay() { }
        public void EndOfDay() 
        {
            _gameObjectInstancesWithSwirly.Clear();
            EndOfDayHook();
        }

        protected virtual void EndOfDayHook() { }
    }
}