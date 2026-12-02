#if Bep
using BepInEx;
using BepInEx.Configuration;
#endif
#if ML
using MelonLoader;
#endif
using System;

namespace BluePrinceArchipelago.Utils
{
    public class ConfigurationEntry<T>
    {
        private ConfigurationCategory _category;
        private string _key;

        private T _defaultValue;

        private T _value { get; set; }

        private string _description;

#if Bep
        private ConfigEntry<T> _configEntry = null;

        private ConfigFile Config => Plugin.Instance.Config;
#endif
#if ML
        private MelonPreferences_Entry<T> _configEntry = null;
#endif

        public ConfigurationEntry(ConfigurationCategory category, string key, T defaultValue, string description = ""){ 
            _category = category;
            _key = key;
            _defaultValue = defaultValue;
            _description = description;

#if ML
            _configEntry = category.GetCategory().CreateEntry<T>(key, defaultValue, key, description);
#endif
#if Bep
            _configEntry = Config.Bind(category.GetCategory(), key, defaultValue, description);
#endif
        }

#if Bep
        public ConfigEntry<T> GetCategory(){
            return _configEntry;
        }
#endif
#if ML
        public MelonPreferences_Entry<T> GetCategory() {
            return _configEntry;
        }
#endif
    }
}