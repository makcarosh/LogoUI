using Rocket.Core.Logging;
using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Threading.Tasks;

namespace ExampleUnturnedPlugin
{
    public class Plugin : RocketPlugin<Configuration>
    {
        public static Plugin Instance;

        protected override void Load()
        {
            Instance = this;

            LoadWorkshop();

            U.Events.OnPlayerConnected += Events_OnPlayerConnected;

            Logger.Log("LogoUI is loaded!");
            Logger.Log("Discord developer: makcarosh", ConsoleColor.Blue);
        }

        private async void Events_OnPlayerConnected(UnturnedPlayer player)
        {

            EffectManager.sendUIEffect(Configuration.Instance.EffectID,Configuration.Instance.EffectKey,player.CSteamID,true );

            EffectManager.sendUIEffectText(Configuration.Instance.EffectKey,player.CSteamID,true,"Nickname",Configuration.Instance.Text);
        }

        public void LoadWorkshop()
        {
            if (Configuration.Instance.WorkshopAutoDownload)
            {
                try
                {
                    WorkshopDownloadConfig cfg = WorkshopDownloadConfig.getOrLoad();

                    if (!cfg.File_IDs.Contains(Configuration.Instance.WorkshopID))
                    {
                        cfg.File_IDs.Add(Configuration.Instance.WorkshopID);
                        Logger.Log($"Workshop ID {Configuration.Instance.WorkshopID} added!");
                    }
                    else
                    {
                        Logger.Log("Workshop ID already exists!");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log(ex);
                }
            }
        }

        protected override void Unload()
        {
            U.Events.OnPlayerConnected -= Events_OnPlayerConnected;

            Logger.Log("LogoUI is unloaded!");
            Logger.Log("Discord developer: makcarosh", ConsoleColor.Blue);

            Instance = null;
        }
    }
}