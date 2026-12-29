using HarmonyLib;
using MegaCrit.Sts2.Core.Timeline;
using MegaCrit.Sts2.Core.Timeline.Epochs;
using TheWildfire.TheWildfireCode.Epochs;

namespace TheWildfire.TheWildfireCode.Patches.EpochPatches;

[HarmonyPatch(typeof(NeowEpoch), "GetTimelineExpansion")]
public class WildfireNeowExpansionPatch
{
    // I think I actually wrote this bit myself because the mod I copied from didn't have an "unlock the first epoch" conceit.
    // But maybe I'm misremembering. I'm not sure about this Activator.CreateInstance stuff I feel like there's got to be a better way.
    // I did decide to try and make things more efficient by not converting from array to list and back more than once if I don't need to.
    // I'm genuinely unsure if this works or is helpful or actually makes things load more efficiently but my experience with card pools makes me think it might.

    private static EpochModel[]? _patchedModels;
    
    [HarmonyPostfix]
    public static void Postfix(ref EpochModel[] __result)
    {
        if (_patchedModels != null)
            __result = _patchedModels;
        var list = new List<EpochModel>(__result);
        EpochModel? epoch = (EpochModel?)Activator.CreateInstance(typeof (Wildfire2Epoch));
        if (epoch == null)
            return;
        if (list.All(e => e.Id != epoch.Id))
        {
            list.Add(epoch);
            _patchedModels = list.ToArray();
            __result = list.ToArray();
        }
        __result = list.ToArray();
    }
}