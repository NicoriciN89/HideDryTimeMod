using ModSettings;
using System.Reflection;

namespace HideDryTimeMod
{
    // Everything that needs ModSettings is in this file. Core only touches it when ModSettings is installed.
    internal static class ModMenu
    {
        internal static HideDryTimeSettings Instance;

        internal static void Register()
        {
            Instance = new HideDryTimeSettings();
            Instance.AddToModSettings("Hide Dry Time", MenuType.Both);
            Instance.UpdateFields();
            Instance.Publish();
        }
    }

    // Same fields as Config, see Publish().
    internal class HideDryTimeSettings : JsonModSettings
    {
        [Section("HD.SECTION", Localize = true)]

        [Name("HD.PRESET", Localize = true)]
        [Description("HD.DESC_PRESET", Localize = true)]
        [Choice(new[] {
            "HD.PRESET_VANILLA", "HD.PRESET_6H", "HD.PRESET_12H", "HD.PRESET_24H", "HD.PRESET_48H",
            "HD.PRESET_72H", "HD.PRESET_168H", "HD.PRESET_CUSTOM", "HD.PRESET_PERCENT"
        }, Localize = true)]
        public int dryPreset = Config.Defaults.dryPreset;

        [Name("HD.DRY_HOURS", Localize = true)]
        [Description("HD.DESC_DRY_HOURS", Localize = true)]
        [Slider(1f, 168f, 168, NumberFormat = "{0:0} h")]
        public float dryTimeHours = Config.Defaults.dryTimeHours;

        [Name("HD.PERCENT", Localize = true)]
        [Description("HD.DESC_PERCENT", Localize = true)]
        [Slider(5f, 200f, 40, NumberFormat = "{0:0}%")]
        public float dryPercent = Config.Defaults.dryPercent;

        [Section("HD.SECTION_EXTRA", Localize = true)]

        [Name("HD.BACKPACK", Localize = true)]
        [Description("HD.DESC_BACKPACK", Localize = true)]
        public bool dryInBackpack = Config.Defaults.dryInBackpack;

        [Name("HD.OUTDOORS", Localize = true)]
        [Description("HD.DESC_OUTDOORS", Localize = true)]
        public bool dryOutdoors = Config.Defaults.dryOutdoors;

        [Name("HD.FIRE", Localize = true)]
        [Description("HD.DESC_FIRE", Localize = true)]
        [Slider(1f, 5f, 9, NumberFormat = "x{0:0.0}")]
        public float fireSpeed = Config.Defaults.fireSpeed;

        [Name("HD.SHOW_LEFT", Localize = true)]
        [Description("HD.DESC_SHOW_LEFT", Localize = true)]
        public bool showTimeLeft = Config.Defaults.showTimeLeft;

        [Section("HD.SECTION_PERTYPE", Localize = true)]

        [Name("HD.BEAR_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool bearHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float bearHideHours = Config.Defaults.bearHideHours;

        [Name("HD.WOLF_PELT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool wolfPeltOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float wolfPeltHours = Config.Defaults.wolfPeltHours;

        [Name("HD.RABBIT_PELT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool rabbitPeltOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float rabbitPeltHours = Config.Defaults.rabbitPeltHours;

        [Name("HD.MOOSE_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool mooseHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float mooseHideHours = Config.Defaults.mooseHideHours;

        [Name("HD.LEATHER_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool leatherHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float leatherHideHours = Config.Defaults.leatherHideHours;

        [Name("HD.GUT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool gutOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float gutHours = Config.Defaults.gutHours;

        [Name("HD.BIRCH_SAPLING", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool birchSaplingOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float birchSaplingHours = Config.Defaults.birchSaplingHours;

        [Name("HD.MAPLE_SAPLING", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool mapleSaplingOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float mapleSaplingHours = Config.Defaults.mapleSaplingHours;

        private int _shown = -1;

        // Sliders are only shown while they count. Called every frame: ModSettings does not
        // report when it resets unconfirmed values as the menu is closed.
        internal void UpdateFields()
        {
            int state = dryPreset
                | (bearHideOverride ? 16 : 0)
                | (wolfPeltOverride ? 32 : 0)
                | (rabbitPeltOverride ? 64 : 0)
                | (mooseHideOverride ? 128 : 0)
                | (leatherHideOverride ? 256 : 0)
                | (gutOverride ? 512 : 0)
                | (birchSaplingOverride ? 1024 : 0)
                | (mapleSaplingOverride ? 2048 : 0);
            if (state == _shown)
                return;
            _shown = state;
            SetFieldVisible(nameof(dryTimeHours), dryPreset == (int)DryTimePreset.Custom);
            SetFieldVisible(nameof(dryPercent), dryPreset == (int)DryTimePreset.Percent);
            SetFieldVisible(nameof(bearHideHours), bearHideOverride);
            SetFieldVisible(nameof(wolfPeltHours), wolfPeltOverride);
            SetFieldVisible(nameof(rabbitPeltHours), rabbitPeltOverride);
            SetFieldVisible(nameof(mooseHideHours), mooseHideOverride);
            SetFieldVisible(nameof(leatherHideHours), leatherHideOverride);
            SetFieldVisible(nameof(gutHours), gutOverride);
            SetFieldVisible(nameof(birchSaplingHours), birchSaplingOverride);
            SetFieldVisible(nameof(mapleSaplingHours), mapleSaplingOverride);
        }

        protected override void OnChange(FieldInfo field, object oldValue, object newValue)
        {
            if (field.Name != nameof(dryPreset))
                return;
            switch ((DryTimePreset)(int)newValue)
            {
                case DryTimePreset.Hours6:   dryTimeHours = 6f;   break;
                case DryTimePreset.Hours12:  dryTimeHours = 12f;  break;
                case DryTimePreset.Hours24:  dryTimeHours = 24f;  break;
                case DryTimePreset.Hours48:  dryTimeHours = 48f;  break;
                case DryTimePreset.Hours72:  dryTimeHours = 72f;  break;
                case DryTimePreset.Hours168: dryTimeHours = 168f; break;
            }
            RefreshGUI();
        }

        protected override void OnConfirm()
        {
            base.OnConfirm();
            Publish();
            int items = Patches.DryTimeApplier.ApplyToAll();
            Core.Log.Msg($"Settings saved: {Config.Current.Describe()}. Updated {items} item(s) in the current game.");
        }

        /// <summary>Puts the confirmed values into effect.</summary>
        internal void Publish()
        {
            var config = new Config();
            foreach (FieldInfo field in typeof(Config).GetFields(BindingFlags.Public | BindingFlags.Instance))
                field.SetValue(config, GetType().GetField(field.Name).GetValue(this));
            Config.Current = config;
        }
    }
}
