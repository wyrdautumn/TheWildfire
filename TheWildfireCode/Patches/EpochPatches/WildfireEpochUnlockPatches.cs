using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Timeline;
using TheWildfire.TheWildfireCode.Epochs;

namespace TheWildfire.TheWildfireCode.Patches.EpochPatches;

[HarmonyPatch]
public class WildfireEpochUnlockPatches
{ 
    // A lot of tedious cleanup on this one, but the fundamentals made sense at least.
    
    [HarmonyPatch(typeof(ProgressSaveManager), "ObtainCharUnlockEpoch")]
    [HarmonyPostfix]
    public static void WildfireUnlockEpochPostfix(ProgressSaveManager __instance, Player localPlayer, int act)
    {
        if (!(localPlayer.Character is Character.TheWildfire))
            return;
        EpochModel? epoch = act switch
        {
            0 => EpochModel.Get(EpochModel.GetId<Wildfire3Epoch>()),
            1 => EpochModel.Get(EpochModel.GetId<Wildfire4Epoch>()),
            2 => EpochModel.Get(EpochModel.GetId<Wildfire6Epoch>()),
            _ => null
        };
        if (epoch != null)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenElitesDefeatedEpoch")]
    [HarmonyPostfix]
    public static void WildfireEliteEpochPostfix(ProgressSaveManager __instance, Player localPlayer)
    {
        if (!(localPlayer.Character is Character.TheWildfire))
            return;
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Wildfire5Epoch>());
        HashSet<ModelId> eliteEncounterIds = ProgressSaveManager.GetEliteEncounters();
        int eliteWins = 0;
        foreach (EncounterStats stats in SaveManager.Instance.Progress.EncounterStats.Values.Where(s => eliteEncounterIds.Contains(s.Id)))
        {
            foreach (FightStats fightStat in stats.FightStats)
            {
                if (fightStat.Character == localPlayer.Character.Id)
                {
                    eliteWins += fightStat.Wins;
                    break;
                }
            }
        }
        if (eliteWins >= 15)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenBossesDefeatedEpoch")]
    [HarmonyPostfix]
    public static void WildfireBossEpochPostfix(ProgressSaveManager __instance, Player localPlayer)
    {
        if (!(localPlayer.Character is Character.TheWildfire))
            return;
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Wildfire1Epoch>());
        HashSet<ModelId> bossEncounters = ModelDb.Acts
            .SelectMany((ActModel a) => a.AllBossEncounters.Select((EncounterModel e) => ((AbstractModel)e).Id))
            .ToHashSet();
        int bossWins = 0;
        foreach (EncounterStats stats in SaveManager.Instance.Progress.EncounterStats.Values.Where(s => bossEncounters.Contains(s.Id)))
        {
            foreach (FightStats fightStat in stats.FightStats)
            {
                if (fightStat.Character == localPlayer.Character.Id)
                {
                    bossWins += fightStat.Wins;
                    break;
                }
            }
        }
        if (bossWins >= 15)
        {
            __instance.TryObtainEpochMidRun(epoch, localPlayer);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "CheckAscensionOneCompleted")]
    [HarmonyPostfix]
    public static void WildfireAscensionEpochPostfix(ProgressSaveManager __instance,
        SerializablePlayer serializablePlayer, SerializableRun serializableRun)
    {
        if (serializableRun.Ascension != 1 || serializablePlayer.CharacterId == null)
            return;
        if (serializablePlayer.CharacterId == ModelDb.GetId<Character.TheWildfire>())
        {
            EpochModel epoch = EpochModel.Get(EpochModel.GetId<Wildfire7Epoch>());
            __instance.TryObtainEpochPostRun(epoch, serializablePlayer, serializableRun);
        }
    }

    [HarmonyPatch(typeof(ProgressSaveManager), "PostRunUnlockCharacterEpochCheck")]
    [HarmonyPostfix]
    public static void UnlockWildfireEpochPostfix(ProgressSaveManager __instance, SerializablePlayer serializablePlayer, SerializableRun serializableRun)
    {
        if (serializablePlayer.CharacterId != ModelDb.GetId<Character.TheWildfire>())
        {
            return;
        }
        EpochModel epoch = EpochModel.Get(EpochModel.GetId<Wildfire2Epoch>());
        __instance.TryObtainEpochPostRun(epoch, serializablePlayer, serializableRun);
    }

    [HarmonyPatch(typeof(SaveManager), "GetCardUnlockEpochIds")]
    [HarmonyPostfix]
    public static void WildfireCardEpochIdsPostfix(ref string[] __result)
    {
        List<string> list = new List<string>(__result)
        {
            EpochModel.GetId<Wildfire3Epoch>(),
            EpochModel.GetId<Wildfire5Epoch>(),
            EpochModel.GetId<Wildfire7Epoch>(),
        };
        __result = list.ToArray();
    }

    [HarmonyPatch(typeof(SaveManager), "GetRelicUnlockEpochIds")]
    [HarmonyPostfix]
    public static void WildfireRelicEpochIdsPostfix(ref string[] __result)
    {
        List<string> list = new List<string>(__result)
        {
            EpochModel.GetId<Wildfire1Epoch>(),
                EpochModel.GetId<Wildfire1Epoch>()
        };
        __result = list.ToArray();
    }
}