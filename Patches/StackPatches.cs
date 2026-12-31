using HarmonyLib;
using Il2Cpp;

namespace HideDryTimeMod.Patches
{
    // When an item has dried, the game makes ONE dry item and destroys the fresh one, without looking
    // at how many units it held: five saplings in one stack became a single dry sapling.
    [HarmonyPatch(typeof(EvolveItem), nameof(EvolveItem.DoEvolution))]
    internal static class EvolveItem_DoEvolution_Patch
    {
        /// <summary>Units of the stack that is turning dry right now, 0 at any other time.</summary>
        internal static int Units;

        private static void Prefix(EvolveItem __instance)
        {
            GearItem gear = __instance.m_GearItem;
            StackableItem stack = gear == null ? null : gear.m_StackableItem;
            Units = stack == null ? 0 : stack.m_Units;
        }

        private static void Finalizer() => Units = 0;
    }

    // The dry item gets its units as soon as it is made, before the game puts it into the backpack.
    [HarmonyPatch(typeof(GearItem), nameof(GearItem.InstantiateGearItem), typeof(string))]
    internal static class GearItem_InstantiateGearItem_Patch
    {
        private static void Postfix(GearItem __result)
        {
            int units = EvolveItem_DoEvolution_Patch.Units;
            if (units <= 1 || __result == null)
                return;
            StackableItem stack = __result.GetComponent<StackableItem>();
            if (stack != null)
                stack.m_Units = units;
            else
                Core.Log.Warning($"{__result.name} does not stack: {units - 1} dried item(s) lost.");
        }
    }
}
