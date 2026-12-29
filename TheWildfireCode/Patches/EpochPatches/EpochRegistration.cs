using System.Reflection;
using MegaCrit.Sts2.Core.Timeline;
using TheWildfire.TheWildfireCode.Epochs;

namespace TheWildfire.TheWildfireCode.Patches.EpochPatches;

public class EpochRegistration
{
    // Honestly the main thing that simplifies this is just using the publicizer instead of a tangled web of reflection.
    // Also, after taking a closer look at the basegame code, yeah I guess this Activator.CreateInstance stuff might make sense after all.
    
        internal static readonly Type[] WildfireEpochTypes =
    [
        typeof(Wildfire1Epoch),
        typeof(Wildfire2Epoch),
        typeof(Wildfire3Epoch),
        typeof(Wildfire4Epoch),
        typeof(Wildfire5Epoch),
        typeof(Wildfire6Epoch),
        typeof(Wildfire7Epoch)
    ];

    public static void RegisterEpochs()
    {
        RegisterEpochModels();
        RegisterStoryModel();
    }

    private static void RegisterEpochModels()
    {
        foreach (var type in WildfireEpochTypes)
        {
            EpochModel? epoch = (EpochModel?)Activator.CreateInstance(type);
            if (epoch == null)
                continue;
            string id = epoch.Id;

            if (EpochModel._epochTypeDictionary.ContainsKey(id))
            {
                continue;
            }

            EpochModel._epochTypeDictionary[id] = type;
            EpochModel._typeToIdDictionary[type] = id;
            EpochModel._allEpochs.Add(type);
        }
        EpochModel._allEpochIds = null;
        MainFile.Logger.Info("Wildfire Epochs registered");
    }

    private static void RegisterStoryModel()
    {
        string storyId = WildfireStory.PublicId;
        if (StoryModel._storyTypeDictionary.ContainsKey(storyId))
        {
            return;
        }
        StoryModel._storyTypeDictionary[storyId] = typeof(WildfireStory);
        MainFile.Logger.Info("Wildfire Story registered");
    }
}