using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewValley;

namespace ShareExperience;

public class SpaceCoreApiUtil
{
    public static ISpaceCoreApi scApi;

    private static string translate(string key)
    {
        Translation val = ModEntry.ModInstance.Helper.Translation.Get("sse." + key);
        if (val != null && val.HasValue())
        {
            return val;
        }
        return key;
    }

    public static void init(Mod mod)
    {
        mod.Helper.Events.GameLoop.GameLaunched += delegate
        {
            ISpaceCoreApi spaceCoreApi = null;
            try
            {
                spaceCoreApi = mod.Helper.ModRegistry.GetApi<ISpaceCoreApi>("spacechase0.SpaceCore");
            }
            catch (Exception)
            {
                ModEntry.ModInstance.Monitor.Log("can not get SpaceCore MOD Api", (LogLevel)3);
            }
            if (spaceCoreApi != null)
            {
                scApi = spaceCoreApi;
            }
        };
    }

    public static List<Tuple<string, int, int>> GetExperienceAndLevelsForCustomSkill(Farmer farmer)
    {
        if (scApi != null)
        {
            return scApi.GetExperienceAndLevelsForCustomSkill(farmer);
        }
        return null;
    }

    public static void AddExperienceForCustomSkill(Farmer farmer, string skill, int amt)
    {
        if (scApi != null)
        {
            scApi.AddExperienceForCustomSkill(farmer, skill, amt);
        }
    }

    public static string GetDisplayNameOfCustomSkill(string skill)
    {
        if (scApi != null)
        {
            return scApi.GetDisplayNameOfCustomSkill(skill);
        }
        return skill;
    }

    internal static int GetLevelForCustomSkill(Farmer player, string skill)
    {
        if (scApi != null)
        {
            return scApi.GetLevelForCustomSkill(player, skill);
        }
        return 0;
    }

    internal static void printSkillLog(Farmer farmer)
    {
        List<Tuple<string, int, int>> experienceAndLevelsForCustomSkill = GetExperienceAndLevelsForCustomSkill(farmer);
        if (experienceAndLevelsForCustomSkill == null || experienceAndLevelsForCustomSkill.Count <= 0)
        {
            return;
        }
        foreach (Tuple<string, int, int> item in experienceAndLevelsForCustomSkill)
        {
            ModEntry.ModInstance.Monitor.Log($"SpaceCore-{item.Item1} {GetDisplayNameOfCustomSkill(item.Item1)} Lv.{item.Item3} xp.{item.Item2}", (LogLevel)1);
        }
    }

    internal static void printSkillIdLog(Farmer farmer)
    {
        List<Tuple<string, int, int>> experienceAndLevelsForCustomSkill = GetExperienceAndLevelsForCustomSkill(farmer);
        if (experienceAndLevelsForCustomSkill == null || experienceAndLevelsForCustomSkill.Count <= 0)
        {
            return;
        }
        string text = "SpaceCore Skills: ";
        foreach (Tuple<string, int, int> item in experienceAndLevelsForCustomSkill)
        {
            text = text + item.Item1 + ", ";
        }
        ModEntry.ModInstance.Monitor.Log(text, (LogLevel)1);
    }
}
