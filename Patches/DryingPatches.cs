using HarmonyLib;
using Il2Cpp;
using System;
using UnityEngine;
using FireList = Il2CppSystem.Collections.Generic.List<Il2Cpp.Fire>;

namespace HideDryTimeMod.Patches
{
    // The game asks this before it lets an item dry: only on the ground and only indoors.
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.CanEvolve))]
    internal static class EvolveItem_CanEvolve_Patch
    {
        private static void Postfix(EvolveItem __instance, ref bool __result)
        {
            if (__result || (!Config.Current.dryInBackpack && !Config.Current.dryOutdoors))
                return;
            GearItem gear = __instance.m_GearItem;
            if (gear == null || __instance.IsInspectingFromHarvest())
                return;
            if (gear.m_InPlayerInventory)
                __result = Config.Current.dryInBackpack;
            else if (!gear.IsInsideContainer())
                __result = Config.Current.dryOutdoors;
        }
    }

    // Near a burning fire the time the game has just added counts several times.
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.Update))]
    internal static class EvolveItem_Update_Patch
    {
        private const float FireRadius = 5f;
        private static FireList _fires;

        private static void Prefix(EvolveItem __instance, out float __state) =>
            __state = __instance.m_TimeSpentEvolvingGameHours;

        private static void Postfix(EvolveItem __instance, float __state)
        {
            float speed = Config.Current.fireSpeed;
            if (speed <= 1f || __instance == null)
                return;
            float added = __instance.m_TimeSpentEvolvingGameHours - __state;
            if (added > 0f && NearFire(__instance))
                __instance.m_TimeSpentEvolvingGameHours += added * (speed - 1f);
        }

        private static bool NearFire(EvolveItem item)
        {
            FireManager manager = GameManager.GetFireManagerComponent();
            if (manager == null)
                return false;
            // Things in the backpack stay where they were picked up, so ask for the player instead.
            bool carried = item.m_GearItem != null && item.m_GearItem.m_InPlayerInventory;
            Vector3 position = carried ? GameManager.GetPlayerTransform().position : item.transform.position;
            _fires ??= new FireList();
            _fires.Clear();
            manager.GetFiresWithinRangeOfPosition(position, FireRadius, _fires);
            foreach (Fire fire in _fires)
                if (fire != null && fire.IsBurning())
                    return true;
            return false;
        }
    }

    // "(36% dry)" -> "(36% dry, 8 h left)"
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.GetEvolvedPercentString))]
    internal static class EvolveItem_PercentString_Patch
    {
        private static void Postfix(EvolveItem __instance, ref string __result)
        {
            if (!Config.Current.showTimeLeft || string.IsNullOrEmpty(__result))
                return;
            string left = string.Format(LocalizationManager.Get("HD.HOURS_LEFT"), TimeLeft.Hours(__instance));
            char last = __result[__result.Length - 1];
            __result = last is ')' or '）'
                ? __result.Substring(0, __result.Length - 1) + ", " + left + last
                : __result + ", " + left;
        }
    }

    // The game's text in the inventory always names the full drying time. Let it name the rest instead.
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.GetTimeToDryStringInventory))]
    internal static class EvolveItem_TimeToDryString_Patch
    {
        private static void Prefix(EvolveItem __instance, out float __state)
        {
            __state = __instance.m_TimeToEvolveGameDays;
            if (Config.Current.showTimeLeft)
                __instance.m_TimeToEvolveGameDays = TimeLeft.Hours(__instance) / DryTimeApplier.HoursPerGameDay;
        }

        private static void Finalizer(EvolveItem __instance, float __state) =>
            __instance.m_TimeToEvolveGameDays = __state;
    }

    internal static class TimeLeft
    {
        /// <summary>In-game hours the item still needs, rounded up.</summary>
        internal static float Hours(EvolveItem item) => MathF.Ceiling(Math.Max(
            item.m_TimeToEvolveGameDays * DryTimeApplier.HoursPerGameDay - item.m_TimeSpentEvolvingGameHours, 1f));
    }
}
