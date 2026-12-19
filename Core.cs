using MelonLoader;

[assembly: MelonInfo(typeof(HideDryTimeMod.Core), "HideDryTimeMod", HideDryTimeMod.Core.Version, "NnicolaeN")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 160, 120, 60)]

namespace HideDryTimeMod
{
    public sealed class Core : MelonMod
    {
        public const string Version = "1.3.0";
        internal static MelonLogger.Instance Log;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
            Settings.OnLoad();
            Log.Msg($"HideDryTimeMod v{Version} loaded. Drying: {Settings.Describe()}");
        }

        public override void OnUpdate() => Settings.instance?.UpdateFields();
    }
}
