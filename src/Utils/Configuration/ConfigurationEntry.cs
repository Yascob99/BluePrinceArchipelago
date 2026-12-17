#if Bep
using BepInEx.Configuration;
#endif
#if ML
using MelonLoader;
#endif
using System;
using System.Collections.Generic;
using System.Linq;

namespace BluePrinceArchipelago.Utils
{

    /// <summary>
    ///     A generic parent type so ConfigurationEntries can be stored in the same list.
    /// </summary>
    /// <param name="category">The category of the Entry.</param>
    /// <param name="key">The string key of the Entry.</param>
    /// <param name="description">The description of the Entry.</param>
    public abstract class ConfigurationEntry(ConfigurationCategory category, string key, string description)
    {
        private ConfigurationCategory _category = category;
        private string _key = key;  
        private string _description = description;  

        public string description { get { return _description; } }
    }

    /// <summary>
    ///     Handles all list type Config Entries. It acts as a wrapper to unify the 2 config systems.
    /// </summary>
    /// <typeparam name="TList">The List provided.</typeparam>
    /// <typeparam name="T">The type of the list.</typeparam>
    public class ConfigurationEntry<TList, T> : ConfigurationEntry where TList : IList<T> {

        private List<T> _defaultValue;

#if Bep
        private ConfigEntry<string> _configEntry = null;

        private ConfigFile Config => Plugin.Instance.Config;
#endif
#if ML
        private MelonPreferences_Entry<string> _configEntry = null;

        
#endif


#if ML

        private MelonPreferences_Category _category = null;

        /// <summary>
        ///     The Construction method for a ConfigurationEntry with a list value
        /// </summary>
        /// <param name="category">The Configuration Category</param>
        /// <param name="key">The string key of the Entry</param>
        /// <param name="defaultValue">The Default Value of the Entry.</param>
        /// <param name="description">The Description of the Entry.</param>
        public ConfigurationEntry(ConfigurationCategory category, string key, List<T> defaultValue, string description = "") : base(category, key, description)
        {
            _category = category.GetCategory();
            _defaultValue = defaultValue;

            string joinedValue = string.Join(", ", defaultValue);

            _configEntry = category.GetCategory().CreateEntry<string>(key, joinedValue, key, description);
            category.GetCategory().SaveToFile();
        }
#endif
#if Bep
        /// <summary>
        ///     The Construction method for a ConfigurationEntry with a list value
        /// </summary>
        /// <param name="category">The Configuration Category</param>
        /// <param name="key">The string key of the Entry</param>
        /// <param name="defaultValue">The Default Value of the Entry.</param>
        /// <param name="description">The Description of the Entry.</param>
        /// <param name="file">The config file the Entry is on.</param>
        public ConfigurationEntry(ConfigurationCategory category, string key, List<T> defaultValue, ConfigFile file, string description = "") : base(category, key, description)
        {
            _defaultValue = defaultValue;

            string joinedValue = string.Join(", ", defaultValue);
            _configEntry = file.Bind(category.GetCategory(), key, joinedValue, description);
        }
#endif

        /// <summary>
        ///     Sets the value of the ConfigurationEntry.
        /// </summary>
        /// <param name="value">The value to Set the ConfigEntry to.</param>
        public void SetValue(List<T> value)
        {
            _configEntry.Value = string.Join(", ", value);
#if ML
            _category.SaveToFile();
#endif
        }

        /// <summary>
        ///     Gets the value of the ConfigurationEntry.
        /// </summary>
        /// <returns>Returns the value of the Configuration Entry</returns>
        public List<T> GetValue()
        {
            // Splits the string on ", " characters then attempts to cast each of those values to the correct output type.
            List<T> value = _configEntry.Value
                .Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(item => (T)Convert.ChangeType(item, typeof(T)))
                .ToList();
            return value;
        }

#if Bep
        /// <summary>
        ///     Gets the BepInEx ConfigEntry.
        /// </summary>
        /// <returns>The BepInEx ConfigEntry.</returns>
        public ConfigEntry<string> GetCategory()
        {
            return _configEntry;
        }
#endif
#if ML
        /// <summary>
        ///     Gets the MelonLoader MelonPreferences_Entry.
        /// </summary>
        /// <returns>The MelonLoader MelonPreferences_Entry.</returns>
        public MelonPreferences_Entry<string> GetCategory() {
            return _configEntry;
        }
#endif
    }

    /// <summary>
    ///     Handles pretty much every other Generic type for Configuration Entries.
    /// </summary>
    /// <typeparam name="T">The Type of the entry's value.</typeparam>
    public class ConfigurationEntry<T> : ConfigurationEntry
    {
        private T _defaultValue;

#if Bep
        private ConfigEntry<T> _configEntry = null;

        private ConfigFile Config => Plugin.Instance.Config;
#endif
#if ML
        private MelonPreferences_Entry<T> _configEntry = null;

        private MelonPreferences_Category _category = null;

        /// <summary>
        ///     The Construction method for a ConfigurationEntry of type T.
        /// </summary>
        /// <param name="category">The Configuration Category</param>
        /// <param name="key">The string key of the Entry</param>
        /// <param name="defaultValue">The Default Value of the Entry.</param>
        /// <param name="description">The Description of the Entry.</param>
        public ConfigurationEntry(ConfigurationCategory category, string key, T defaultValue, string description = "") : base(category, key, description)
        {
            _defaultValue = defaultValue;

            _configEntry = category.GetCategory().CreateEntry<T>(key, defaultValue, key, description);

            _category = category.GetCategory();
        }
#endif
#if Bep
        /// <summary>
        ///     The Construction method for a ConfigurationEntry of type T.
        /// </summary>
        /// <param name="category">The Configuration Category.</param>
        /// <param name="key">The string key of the Entry.</param>
        /// <param name="defaultValue">The Default Value of the Entry.</param>
        /// <param name="file">The file to create the entry on.</param>
        /// <param name="description">The Description of the Entry.</param>
        public ConfigurationEntry(ConfigurationCategory category, string key, T defaultValue, ConfigFile file, string description = "") : base(category, key, description)
        {
            _defaultValue = defaultValue;
            _configEntry = file.Bind(category.GetCategory(), key, defaultValue, description);
        }
#endif
        /// <summary>
        ///     Sets the value of the ConfigurationEntry (and in the config itself).
        /// </summary>
        /// <param name="value">The value to set the ConfigurationEntry to.</param>
        public void SetValue(T value)
        {
            _configEntry.Value = value;
#if ML
            _category.SaveToFile();
#endif
        }
        /// <summary>
        ///     Gets the current value of the ConfigurationEntry
        /// </summary>
        /// <returns>Returns a value of Type T.</returns>
        public T GetValue()
        {
            return _configEntry.Value;     
        }

#if Bep
        /// <summary>
        ///     Gets the MelonLoader MelonPreferences_Entry.
        /// </summary>
        /// <returns>The MelonLoader MelonPreferences_Entry.</returns>
        public ConfigEntry<T> GetEntry(){
            return _configEntry;
        }


#endif
#if ML
        /// <summary>
        ///     Gets the MelonLoader MelonPreferences_Entry.
        /// </summary>
        /// <returns>The MelonLoader MelonPreferences_Entry.</returns>
        public MelonPreferences_Entry<T> GetEntry() {
            return _configEntry;
        }
#endif
    }
}