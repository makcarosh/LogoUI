using Rocket.API;

namespace ExampleUnturnedPlugin
{
    public class Configuration : IRocketPluginConfiguration
    {
        public string Text;
        public short EffectKey;
        public ushort EffectID;
        public bool WorkshopAutoDownload;
        public ulong WorkshopID;

        public void LoadDefaults()
        {
            Text = "Aremi Studio";
            EffectKey = 12311;
            EffectID = 31920;
            WorkshopAutoDownload = true;
            WorkshopID = 3721645922;
        }
    }
}