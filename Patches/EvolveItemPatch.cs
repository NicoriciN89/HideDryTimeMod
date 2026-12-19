using HarmonyLib;
using Il2Cpp;
using System.Collections.Generic;
using UnityEngine;

namespace HideDryTimeMod.Patches
{
    /// <summary>
    /// Fresh hides, pelts, gut and saplings use EvolveItem; drying duration is stored as game days.
    /// One in-game day = 24 hours on the survival clock.
    /// </summary>
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.Awake))]
    internal static class EvolveItem_Awake_Patch
    {
        private static void Postfix(EvolveItem __instance) => DryTimeApplier.Apply(__instance);
    }

    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.Deserialize))]
    internal static class EvolveItem_Deserialize_Patch
    {
        private static void Postfix(EvolveItem __instance) => DryTimeApplier.Apply(__instance);
    }

    internal static class DryTimeApplier
    {
        private const float HoursPerGameDay = 24f;

        // The game's own drying time per prefab, remembered before the first change so that
        // "Vanilla" can bring it back without a reload.
        private static readonly Dictionary<string, float> VanillaDays = new();

        internal static void Apply(EvolveItem item)
        {
            if (item == null)
                return;

            string name = PrefabName(item);
            if (!VanillaDays.TryGetValue(name, out float days))
                VanillaDays[name] = days = item.m_TimeToEvolveGameDays;

            float hours = Settings.GetHours(name);
            item.m_TimeToEvolveGameDays = hours > 0f ? hours / HoursPerGameDay : days;
        }

        /// <summary>Applies the current settings to items that are already loaded, including those
        /// in the backpack and in containers (inactive objects).</summary>
        internal static int ApplyToAll()
        {
            int count = 0;
            foreach (EvolveItem item in Resources.FindObjectsOfTypeAll<EvolveItem>())
            {
                // Skip prefabs: they are not in a scene and must keep the vanilla time.
                if (item == null || !item.gameObject.scene.IsValid())
                    continue;
                Apply(item);
                count++;
            }
            return count;
        }

        private static string PrefabName(EvolveItem item)
        {
            string name = item.gameObject.name;
            int clone = name.IndexOf('(');
            return clone < 0 ? name : name.Substring(0, clone).TrimEnd();
        }
    }
}
