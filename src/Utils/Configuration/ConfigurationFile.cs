using System.Collections.Generic;
using System.IO;
#if Bep
using BepInEx;
using BepInEx.Configuration;
using ES3PlayMaker;
using ES3Types;
using SickscoreGames.HUDNavigationSystem;
#endif
#if ML
using MelonLoader;
#endif

namespace BluePrinceArchipelago.Utils
{

    /// <summary>
    ///     A generic Wrapper for the Configuration File. 
    /// </summary>
    public class ConfigurationFile
    {

        private string _path = "";

        public string path {get {return _path;}}

        private bool _createImmediately = true;

        public Dictionary<string,ConfigurationCategory> categories = [];

#if Bep
        private ConfigFile _file = null;
#endif
        public ConfigurationFile(string path, bool createImmediately)
        {
            _path = path;
            _createImmediately = createImmediately;
#if Bep
            _file = new ConfigFile(path, createImmediately);
#endif
        }
        public ConfigurationCategory CreateCategory(string name)
        {
#if ML
             ConfigurationCategory category = new ConfigurationCategory(name, _path);
#endif
#if Bep
            ConfigurationCategory category = new ConfigurationCategory(name, _file);
#endif

            categories[name] = category;
            return category;
        }
    }
}