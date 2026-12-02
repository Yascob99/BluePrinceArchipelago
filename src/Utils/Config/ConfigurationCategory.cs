#if Bep
using BepInEx.Configuration;
#endif
#if ML
using MelonLoader;
#endif
using System;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;

namespace BluePrinceArchipelago.Utils
{
    public class ConfigurationCategory
    {
        private string _name = "";

        #if ML
        private MelonPreferences_Category _value = null;
        #endif

        public List<ConfigurationEntry> Entries { get; set; }

        public ConfigurationCategory(string name)
        {
            _name = name;
            #if ML
            _value = MelonPreferences.CreateCategory(name);
            #endif
        }
        public string GetName() {
            return _name;
        }

#if Bep
        public string GetCategory() { 
            return GetName();
        }
#endif
#if ML
        public MelonPreferences_Category GetCategory() {
            return _value;
        }
#endif
        public ConfigurationEntry<T> AddEntry<T>(string key, T defaultValue, string description = "") {
            return new ConfigurationEntry<T>(this, key, defaultValue, description);
        }
    }
}