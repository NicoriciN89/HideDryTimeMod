using ModSettings;
using System.Reflection;

namespace HideDryTimeMod
{
    internal enum DryTimePreset
    {
        Vanilla = 0,
        Hours6 = 1,
        Hours12 = 2,
        Hours24 = 3,
        Hours48 = 4,
        Hours72 = 5,
        Hours168 = 6,
        Custom = 7,
    }

    internal static class Settings
    {
        internal static HideDryTimeSettings instance;

        internal static void OnLoad()
        {
            instance = new HideDryTimeSettings();
            instance.AddToModSettings("Hide Dry Time", MenuType.Both);
            instance.UpdateFields();
        }

        internal static string Describe()
        {
            if (instance == null)
                return "?";
            string global = instance.dryPreset == (int)DryTimePreset.Vanilla
                ? "vanilla"
                : $"{instance.dryTimeHours:0} in-game hours";
            return $"{global} (global), {instance.OverrideCount()} per-type override(s)";
        }

        /// <summary>Drying time in in-game hours for an item, or 0 to keep the game's own time.</summary>
        internal static float GetHours(string prefabName)
        {
            if (instance == null)
                return 0f;

            float hours = prefabName switch
            {
                "GEAR_BearHide"     => instance.bearHideOverride     ? instance.bearHideHours     : 0f,
                "GEAR_WolfPelt"     => instance.wolfPeltOverride     ? instance.wolfPeltHours     : 0f,
                "GEAR_RabbitPelt"   => instance.rabbitPeltOverride   ? instance.rabbitPeltHours   : 0f,
                "GEAR_MooseHide"    => instance.mooseHideOverride    ? instance.mooseHideHours    : 0f,
                "GEAR_LeatherHide"  => instance.leatherHideOverride  ? instance.leatherHideHours  : 0f,
                "GEAR_Gut"          => instance.gutOverride          ? instance.gutHours          : 0f,
                "GEAR_BirchSapling" => instance.birchSaplingOverride ? instance.birchSaplingHours : 0f,
                "GEAR_MapleSapling" => instance.mapleSaplingOverride ? instance.mapleSaplingHours : 0f,
                _ => 0f,
            };
            if (hours > 0f)
                return hours < 1f ? 1f : hours;

            if (instance.dryPreset == (int)DryTimePreset.Vanilla)
                return 0f;
            return instance.dryTimeHours < 1f ? 1f : instance.dryTimeHours;
        }
    }

    // Field names are the keys of the player's HideDryTimeMod.json: renaming one resets that setting.
    internal class HideDryTimeSettings : JsonModSettings
    {
        [Section("HD.SECTION", Localize = true)]

        [Name("HD.PRESET", Localize = true)]
        [Description("HD.DESC_PRESET", Localize = true)]
        [Choice(new[] {
            "HD.PRESET_VANILLA", "HD.PRESET_6H", "HD.PRESET_12H", "HD.PRESET_24H",
            "HD.PRESET_48H", "HD.PRESET_72H", "HD.PRESET_168H", "HD.PRESET_CUSTOM"
        }, Localize = true)]
        public int dryPreset = (int)DryTimePreset.Hours24;

        [Name("HD.DRY_HOURS", Localize = true)]
        [Description("HD.DESC_DRY_HOURS", Localize = true)]
        [Slider(1f, 168f, 168, NumberFormat = "{0:0} h")]
        public float dryTimeHours = 24f;

        [Section("HD.SECTION_PERTYPE", Localize = true)]

        [Name("HD.BEAR_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool bearHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float bearHideHours = 288f;

        [Name("HD.WOLF_PELT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool wolfPeltOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float wolfPeltHours = 168f;

        [Name("HD.RABBIT_PELT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool rabbitPeltOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float rabbitPeltHours = 72f;

        [Name("HD.MOOSE_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool mooseHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float mooseHideHours = 240f;

        [Name("HD.LEATHER_HIDE", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool leatherHideOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float leatherHideHours = 120f;

        [Name("HD.GUT", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool gutOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float gutHours = 120f;

        [Name("HD.BIRCH_SAPLING", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool birchSaplingOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float birchSaplingHours = 96f;

        [Name("HD.MAPLE_SAPLING", Localize = true)]
        [Description("HD.DESC_TOGGLE", Localize = true)]
        public bool mapleSaplingOverride = false;

        [Name("HD.ITEM_HOURS", Localize = true)]
        [Description("HD.DESC_ITEM_HOURS", Localize = true)]
        [Slider(1f, 336f, 336, NumberFormat = "{0:0} h")]
        public float mapleSaplingHours = 144f;

        private int _shown = -1;

        // Sliders are only shown while they count. Called every frame: ModSettings does not
        // report when it resets unconfirmed values as the menu is closed.
        internal void UpdateFields()
        {
            int state = (dryPreset == (int)DryTimePreset.Custom ? 1 : 0)
                | (bearHideOverride ? 2 : 0) | (wolfPeltOverride ? 4 : 0) | (rabbitPeltOverride ? 8 : 0)
                | (mooseHideOverride ? 16 : 0) | (leatherHideOverride ? 32 : 0) | (gutOverride ? 64 : 0)
                | (birchSaplingOverride ? 128 : 0) | (mapleSaplingOverride ? 256 : 0);
            if (state == _shown)
                return;
            _shown = state;
            SetFieldVisible(nameof(dryTimeHours), dryPreset == (int)DryTimePreset.Custom);
            SetFieldVisible(nameof(bearHideHours), bearHideOverride);
            SetFieldVisible(nameof(wolfPeltHours), wolfPeltOverride);
            SetFieldVisible(nameof(rabbitPeltHours), rabbitPeltOverride);
            SetFieldVisible(nameof(mooseHideHours), mooseHideOverride);
            SetFieldVisible(nameof(leatherHideHours), leatherHideOverride);
            SetFieldVisible(nameof(gutHours), gutOverride);
            SetFieldVisible(nameof(birchSaplingHours), birchSaplingOverride);
            SetFieldVisible(nameof(mapleSaplingHours), mapleSaplingOverride);
        }

        internal int OverrideCount()
        {
            int n = 0;
            foreach (bool on in new[] { bearHideOverride, wolfPeltOverride, rabbitPeltOverride, mooseHideOverride,
                                        leatherHideOverride, gutOverride, birchSaplingOverride, mapleSaplingOverride })
                if (on) n++;
            return n;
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
            int items = Patches.DryTimeApplier.ApplyToAll();
            Core.Log?.Msg($"Settings saved: {Settings.Describe()}. Updated {items} item(s) in the current game.");
        }
    }
}
