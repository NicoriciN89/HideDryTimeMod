using MelonLoader;
using System;
using System.Runtime.CompilerServices;

[assembly: MelonInfo(typeof(HideDryTimeMod.Core), "HideDryTimeMod", HideDryTimeMod.Core.Version, "NnicolaeN")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 160, 120, 60)]
[assembly: MelonOptionalDependencies("ModSettings")]

namespace HideDryTimeMod
{
    public sealed class Core : MelonMod
    {
        public const string Version = "1.4.0";
        internal static MelonLogger.Instance Log;
        private static bool _menu;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
            // ModSettings is optional: without it these calls fail as their types cannot be loaded.
            try
            {
                RegisterMenu();
                _menu = true;
            }
            catch (Exception ex) when (ex is System.IO.FileNotFoundException or TypeLoadException)
            {
                Log.Warning("ModSettings is not installed, so there is no settings menu. Settings are read from Mods/HideDryTimeMod.json.");
                Config.LoadFile();
            }
            Log.Msg($"HideDryTimeMod v{Version} loaded. Drying: {Config.Current.Describe()}");
        }

        public override void OnUpdate()
        {
            if (_menu)
                UpdateMenu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RegisterMenu() => ModMenu.Register();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void UpdateMenu() => ModMenu.Instance.UpdateFields();
    }
}
