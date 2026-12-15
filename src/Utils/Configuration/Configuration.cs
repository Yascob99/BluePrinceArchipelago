#if Bep
using BepInEx;
#endif
#if ML
using MelonLoader;
#endif
using System.IO;
using System.Collections.Generic;

namespace BluePrinceArchipelago.Utils
{
    public class ModConfig
    {
        public ConfigurationFile file = null;

        public ModConfig() 
        {
#if Bep
            file = new ConfigurationFile(Path.Combine(Paths.PluginPath, "ModConfig.cfg"), true);
#endif
#if ML
            file = new ConfigurationFile(Path.Combine(LoaderConfig.Current.Loader.BaseDirectory, "Mods", "ModConfig.cfg"), true);
#endif
            file.CreateCategory("ServerSettings");

            file.categories["ServerSettings"].AddEntry<string>("Uri", "localhost:38281", "The default server to list in UI by default.");
            file.categories["ServerSettings"].AddEntry<string>("SlotName", "Player1", "The defualt slotname for the connection UI.");

            file.CreateCategory("ModOptions");

            file.categories["ModOptions"].AddEntry<bool>("IntroSkip", true, "Whether to skip intros on starting the game.");
            file.categories["ModOptions"].AddEntry<bool>("SacredHourSkip", true, "Whether sacred hour unlocks require actually waiting for the sacred hour.");

            file.CreateCategory("DeathLinkOptions");

            file.categories["DeathLinkOptions"].AddEntry<bool>("OverrideDeathLinkSettings", false, "Whether the local config should override DeathlinkSettings");
            file.categories["DeathLinkOptions"].AddEntry<DeathLinkType>("DeathLinkType", DeathLinkType.option_none, "The DeathLink Type to override as.");
            file.categories["DeathLinkOptions"].AddEntry<bool>("DeathLinkMonkException", true, "Whether monking rooms should count as a DeathLink.");
            file.categories["DeathLinkOptions"].AddEntry<bool>("DeathLinkBedroomException", true, "Whether ending the day in a bedroom should count as a DeathLink.");
            file.categories["DeathLinkOptions"].AddEntry<List<string>>("DeathLinkExceptionList", [], "A list of rooms to ignore for DeathLinks.");
            file.categories["DeathLinkOptions"].AddEntry<int>("DeathLinkGrace", 0, "The number of times the player can die before triggering a DeathLink. 0 means off.");
            file.categories["DeathLinkOptions"].AddEntry<int>("DeathLinkProtection", 0, "The number of times the player can recieve a deathlink before actually being killed. 0 means off.");
        }
    }
}