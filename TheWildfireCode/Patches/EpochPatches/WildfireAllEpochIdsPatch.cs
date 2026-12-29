using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;

namespace TheWildfire.TheWildfireCode.Patches.EpochPatches;

[HarmonyPatch(typeof(EpochModel), nameof(EpochModel.AllEpochIds), MethodType.Getter)]
public class WildfireAllEpochIdsPatch
{
    // This class actually seems relatively reasonable and I didn't have a whole lot to refactor.
    // Still unsure about this Activator.CreateInstance stuff though. There's gotta be a better way, right?
    
    private static IReadOnlyList<string>? _patchedList;

    [HarmonyPostfix]
    public static void Postfix(ref IReadOnlyList<string> __result)
    {
        if (_patchedList != null)
        {
            __result = _patchedList;
            return;
        }
        var list = new List<string>(__result);
        bool changed = false;
        foreach (var type in EpochRegistration.WildfireEpochTypes)
        {
            EpochModel? epoch = (EpochModel?)Activator.CreateInstance(type);
            if (epoch != null && !list.Contains(epoch.Id))
            {
                list.Add(epoch.Id);
                changed = true;
            }
        }
        if (changed)
        {
            _patchedList = list.AsReadOnly();
            __result = _patchedList;
        }
    }
}