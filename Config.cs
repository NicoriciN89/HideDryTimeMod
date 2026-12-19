using MelonLoader.Utils;
using System;
using System.IO;
using System.Text.Json;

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
        Percent = 8,
    }

    /// <summary>
    /// The settings in effect. Does not depend on ModSettings, which is optional.
    /// Field names are the keys of the player's HideDryTimeMod.json: renaming one resets that setting.
    /// </summary>
    public sealed class Config
    {
        internal static readonly Config Defaults = new();
        internal static Config Current = new();

        public int dryPreset = (int)DryTimePreset.Hours24;
        public float dryTimeHours = 24f;
        public float dryPercent = 50f;

        public bool bearHideOverride, wolfPeltOverride, rabbitPeltOverride, mooseHideOverride;
        public bool leatherHideOverride, gutOverride, birchSaplingOverride, mapleSaplingOverride;

        public float bearHideHours = 288f;
        public float wolfPeltHours = 168f;
        public float rabbitPeltHours = 72f;
        public float mooseHideHours = 240f;
        public float leatherHideHours = 120f;
        public float gutHours = 120f;
        public float birchSaplingHours = 96f;
        public float mapleSaplingHours = 144f;

        public bool dryInBackpack = false;
        public bool dryOutdoors = false;
        public float fireSpeed = 1f;
        public bool showTimeLeft = true;

        /// <summary>Drying time of an item in in-game hours.</summary>
        internal float GetHours(string prefabName, float vanillaHours)
        {
            float? own = prefabName switch
            {
                "GEAR_BearHide"     => bearHideOverride     ? bearHideHours     : null,
                "GEAR_WolfPelt"     => wolfPeltOverride     ? wolfPeltHours     : null,
                "GEAR_RabbitPelt"   => rabbitPeltOverride   ? rabbitPeltHours   : null,
                "GEAR_MooseHide"    => mooseHideOverride    ? mooseHideHours    : null,
                "GEAR_LeatherHide"  => leatherHideOverride  ? leatherHideHours  : null,
                "GEAR_Gut"          => gutOverride          ? gutHours          : null,
                "GEAR_BirchSapling" => birchSaplingOverride ? birchSaplingHours : null,
                "GEAR_MapleSapling" => mapleSaplingOverride ? mapleSaplingHours : null,
                _ => null,
            };
            float hours = own ?? (DryTimePreset)dryPreset switch
            {
                DryTimePreset.Vanilla => vanillaHours,
                DryTimePreset.Percent => vanillaHours * dryPercent / 100f,
                _ => dryTimeHours,
            };
            return Math.Max(hours, 1f);
        }

        internal string Describe()
        {
            string global = (DryTimePreset)dryPreset switch
            {
                DryTimePreset.Vanilla => "vanilla",
                DryTimePreset.Percent => $"{dryPercent:0}% of vanilla",
                _ => $"{dryTimeHours:0} in-game hours",
            };
            int own = 0;
            foreach (bool on in new[] { bearHideOverride, wolfPeltOverride, rabbitPeltOverride, mooseHideOverride,
                                        leatherHideOverride, gutOverride, birchSaplingOverride, mapleSaplingOverride })
                if (on) own++;
            return $"{global} (global), {own} per-type override(s), backpack {(dryInBackpack ? "on" : "off")}, "
                + $"outdoors {(dryOutdoors ? "on" : "off")}, near fire x{fireSpeed:0.0}";
        }

        /// <summary>Reads the file that ModSettings would use, or creates it, so it can be edited by hand.</summary>
        internal static void LoadFile()
        {
            string path = Path.Combine(MelonEnvironment.ModsDirectory, "HideDryTimeMod.json");
            var options = new JsonSerializerOptions { IncludeFields = true, WriteIndented = true };
            try
            {
                if (File.Exists(path))
                    Current = JsonSerializer.Deserialize<Config>(File.ReadAllText(path), options) ?? new();
                else
                    File.WriteAllText(path, JsonSerializer.Serialize(Current, options));
            }
            catch (Exception ex)
            {
                Core.Log.Warning($"Could not read {path}, using the defaults: {ex.Message}");
            }
        }
    }
}
