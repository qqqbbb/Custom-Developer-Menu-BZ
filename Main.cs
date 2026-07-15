using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using System.Reflection;

namespace Custom_Developer_Menu_BZ
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    [BepInDependency("com.snmodding.nautilus")]
    public class Main : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "qqqbbb.SubnauticaBZ.CustomDeveloperMenu";
        public const string PLUGIN_NAME = "Custom Developer Menu";
        public const string PLUGIN_VERSION = "1.0.1";
        public new static ManualLogSource logger { get; private set; }
        private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();
        public static Config config = new Config();

        private void Awake()
        {
            // set project-scoped logger instance
            logger = base.Logger;

            // Initialize custom prefabs
            //InitializePrefabs();

            // register harmony patches, if there are any
            Harmony.CreateAndPatchAll(Assembly, $"{PLUGIN_GUID}");
            Logger.LogInfo($"Plugin {PLUGIN_NAME} is loaded!");
        }

        private void Start()
        {
            config.Load();
            //WaitScreenHandler.RegisterLateLoadTask(PLUGIN_NAME, task => LoadedGameSetup());
            SaveUtils.RegisterOnQuitEvent(Patches.CleanUp);
        }
    }
}