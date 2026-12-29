using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;

namespace TheWildfire.TheWildfireCode.Patches.EpochPatches;

[HarmonyPatch]
public class WildfireEpochPortraitPatch
{
    [HarmonyPatch(typeof(EpochModel), nameof(EpochModel.ResolvedPortraitPath), MethodType.Getter)]
    [HarmonyPostfix]
    public static void PlaceholderPortraitPathPostfix(EpochModel __instance, ref string __result)
    {
        if (__instance.Id.StartsWith("THEWILDFIRE-"))
        {
            __result = "res://TheWildfire/images/epochs/" + __instance.Id.ToLowerInvariant() + ".png";
        }
    }

    [HarmonyPatch(typeof(EpochModel), "PackedPortraitPath", MethodType.Getter)]
    [HarmonyPostfix]
    public static void WildfirePortraitPathPostfix(EpochModel __instance, ref string __result)
    {
        if (__instance.Id.StartsWith("THEWILDFIRE-"))
        {
            __result = "res://TheWildfire/images/epochs/" + __instance.Id.ToLowerInvariant() + "_small.png";
        }
    }
}