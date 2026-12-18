using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace BluePrinceArchipelago.Items
{
    public interface IGameItem
    {
        // TODO: Life cycle
        public void OnSpawn();

        public void OnFind();

        public void OnTrade();

        public void OnUsed();

        public void StartOfDay();

        public void EndOfDay();
    }

    public interface ISwirlable
    {
        public void AddSwirly(); //TODO: The name is terrible as it also adds pickup notifications.

        public void RemoveAllSwirlies();
    }

    public interface INotifiable
    {
        public void ReplaceNotifications();
    }


    public abstract class GameItem : IObtainable, ISwirlable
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
    }
}