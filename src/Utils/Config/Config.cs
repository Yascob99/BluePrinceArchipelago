#if Bep
using BepInEx.Configuration;
#endif
#if ML
using MelonLoader;
#endif

namespace BluePrinceArchipelago.Utils
{
    class ModConfig
    {
        public string path {  get; set; }
    }
}