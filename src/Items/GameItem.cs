using UnityEngine;

namespace BluePrinceArchipelago.Items
{
    public abstract class GameItem : IObtainable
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
    }
}