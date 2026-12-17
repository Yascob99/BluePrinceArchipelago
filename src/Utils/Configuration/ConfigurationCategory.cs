#if Bep
using BepInEx.Configuration;
#endif
#if ML
using MelonLoader;
#endif
using System;
using System.Collections.Generic;

namespace BluePrinceArchipelago.Utils
{

    /// <summary>
    ///     A Generic wrapper for ConfigurationEntries.
    /// </summary>
    public class ConfigurationCategory
    {
        private string _name = "";

#if ML
        private MelonPreferences_Category _value = null;
#endif
#if Bep
        private ConfigFile _file;
#endif

        public Dictionary<string, ConfigurationEntry> entries { get; set; }
#if ML
        /// <summary>
        ///     Creates a new Configuration Entry.
        /// </summary>
        /// <param name="name">The name of the Configuration Entry</param>
        public ConfigurationCategory(string name, string path)
        {
            _name = name;
            _value = MelonPreferences.CreateCategory(name);
            _value.SetFilePath(path);
        }
#endif
#if Bep
        /// <summary>
        ///     Creates a new Configuration Entry.
        /// </summary>
        /// <param name="name">The name of the Configuration Entry.</param>
        /// <param name="file">The configuration file to make the Entry in.</param>
        public ConfigurationCategory(string name, ConfigFile file)
        {
            _name = name;
            _file = file;
        }
        public string GetCategory() { 
            return GetName();
        }
#endif
#if ML
        public MelonPreferences_Category GetCategory(){
            return _value;
        }
#endif
        public string GetName()
        {
            return _name;
        }
        /// <summary>
        ///     Adds an entry to a Config.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="key">The string key of the entry.</param>
        /// <param name="defaultValue">The default value of the entry.</param>
        /// <param name="description">Optional. The Description of the entry.</param>
        /// <returns>The newly CreatedConfigurationEntry.</returns>
        public ConfigurationEntry<T> AddEntry<T>(string key, T defaultValue, string description = "") {
#if Bep
            ConfigurationEntry<T> entry = new ConfigurationEntry<T>(this, key, defaultValue, _file, description);
#endif
#if ML
            ConfigurationEntry<T> entry = new ConfigurationEntry<T>(this, key, defaultValue, description);
#endif
            entries[key] = entry;
            return entry;
        }

        /// <summary>
        ///     Gets a configuration Entry of type T with the given key
        /// </summary>
        /// <typeparam name="T">The Type of the ConfigurationEntry.</typeparam>
        /// <param name="key">The string key of the ConfigurationEntry</param>
        /// <returns>The ConfigurationEntry with the given key in the category. Or null if not found.</returns>
        public ConfigurationEntry<T> GetEntry<T>(string key)
        {
            try
            {
                ConfigurationEntry<T> entry = entries[key] as ConfigurationEntry<T>;
                return  entry;
            }
            catch (Exception ex)
            {
                Logging.LogWarning($"Error Getting Config Entry with key: {key};\n{ex.Message}");
            }
            return null;
        }
    }
}