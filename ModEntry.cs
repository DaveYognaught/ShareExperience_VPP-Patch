using System;
using System.Collections.Generic;
using System.Linq;
using Netcode;
using StardewModdingAPI;
using StardewValley;
using CollectionExtensions = StardewValley.Extensions.CollectionExtensions;

namespace ShareExperience;

// Stub interface to allow compilation without referencing VPP DLL
public interface IVanillaPlusProfessions
{
    int[] LevelExperiences { get; }
}

public class ModEntry : Mod
{
    internal static Mod ModInstance;

    private static bool printLog = false;

    private static string ccDocumentation = "Console Commands:\n\nUsage: --sp s\nshow share skill ids.\n\nUsage: --sp p\nshow experience points.\n\n";

    internal static ModConfig Config { get; set; }

    private static IVanillaPlusProfessions vppApi;
    private static int maxLevel = 10;

    public override void Entry(IModHelper helper)
    {
        ModInstance = (Mod)(object)this;
        Config = Helper.ReadConfig<ModConfig>();

        GenericModConfigMenuUtil.init((Mod)(object)this);
        SpaceCoreApiUtil.init((Mod)(object)this);
        helper.Events.GameLoop.SaveLoaded += delegate
        {
            vppApi = Helper.ModRegistry.GetApi<IVanillaPlusProfessions>("KediDili.VanillaPlusProfessions");
            if (vppApi != null && vppApi.LevelExperiences?.Length > 10)
            {
                maxLevel = vppApi.LevelExperiences.Length;
                Monitor.Log($"Vanilla Plus Professions detected, max level set to {maxLevel}.", LogLevel.Info);
            }
            else
            {
                Monitor.Log($"Vanilla Plus Professions not found, defaulting to max level {maxLevel}.", LogLevel.Info);
            }

            if (Config.IgnoreOldAccumulatedExperience && Context.IsWorldReady)
            {
                Farmer player2 = Game1.player;
                if (player2 != null)
                {
                    try
                    {
                        int baseExperienceForLevel = GetBaseExperienceForLevel(GetMaxLevel());
                        bool flag = player2.experiencePoints[0] >= baseExperienceForLevel;
                        bool flag2 = player2.experiencePoints[1] >= baseExperienceForLevel;
                        bool flag3 = player2.experiencePoints[2] >= baseExperienceForLevel;
                        bool flag4 = player2.experiencePoints[3] >= baseExperienceForLevel;
                        bool flag5 = player2.experiencePoints[4] >= baseExperienceForLevel;
                        if (!(flag && flag2 && flag3 && flag4 && flag5))
                        {
                            if (flag)
                            {
                                Monitor.Log($"Ignore the accumulated experience in save file before : farming {player2.experiencePoints[0] - baseExperienceForLevel}", (LogLevel)1);
                                player2.experiencePoints[0] = baseExperienceForLevel;
                            }
                            if (flag2)
                            {
                                Monitor.Log($"Ignore the accumulated experience in save file before : fishing {player2.experiencePoints[1] - baseExperienceForLevel}", (LogLevel)1);
                                player2.experiencePoints[1] = baseExperienceForLevel;
                            }
                            if (flag3)
                            {
                                Monitor.Log($"Ignore the accumulated experience in save file before : foraging {player2.experiencePoints[2] - baseExperienceForLevel}", (LogLevel)1);
                                player2.experiencePoints[2] = baseExperienceForLevel;
                            }
                            if (flag4)
                            {
                                Monitor.Log($"Ignore the accumulated experience in save file before : mining {player2.experiencePoints[3] - baseExperienceForLevel}", (LogLevel)1);
                                player2.experiencePoints[3] = baseExperienceForLevel;
                            }
                            if (flag5)
                            {
                                Monitor.Log($"Ignore the accumulated experience in save file before : combat {player2.experiencePoints[4] - baseExperienceForLevel}", (LogLevel)1);
                                player2.experiencePoints[4] = baseExperienceForLevel;
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        };
        helper.Events.GameLoop.TimeChanged += delegate
        {
            if (Context.IsWorldReady)
            {
                Farmer player = Game1.player;
                if (player != null)
                {
                    try
                    {
                        if (printLog)
                        {
                            Monitor.Log($"before shareExperience: {player.experiencePoints[0]},{player.experiencePoints[1]},{player.experiencePoints[2]},{player.experiencePoints[3]},{player.experiencePoints[4]} = {player.experiencePoints[0] + player.experiencePoints[1] + player.experiencePoints[2] + player.experiencePoints[3] + player.experiencePoints[4]}", (LogLevel)1);
                        }
                        if (printLog)
                        {
                            SpaceCoreApiUtil.printSkillLog(player);
                        }
                        bool value = shareExperience(player);
                        if (printLog)
                        {
                            Monitor.Log($"after shareExperience: {player.experiencePoints[0]},{player.experiencePoints[1]},{player.experiencePoints[2]},{player.experiencePoints[3]},{player.experiencePoints[4]} = {player.experiencePoints[0] + player.experiencePoints[1] + player.experiencePoints[2] + player.experiencePoints[3] + player.experiencePoints[4]}, {value}", (LogLevel)1);
                        }
                        if (printLog)
                        {
                            SpaceCoreApiUtil.printSkillLog(player);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        };
        helper.ConsoleCommands.Add("--sp", ccDocumentation, dealConsoleCommands);
    }

    private void dealConsoleCommands(string command, string[] args)
    {
        try
        {
            if ((args != null ? args.Length : 0) >= 1)
            {
                Monitor.Log("Deal Command " + command + " " + args[0], 0);
                switch (args[0])
                {
                    case "points":
                    case "p":
                        if (Context.IsWorldReady)
                        {
                            Farmer player2 = Game1.player;
                            if (player2 != null)
                            {
                                string text2 = "";
                                for (int i = 1; i < 11; i++)
                                {
                                    text2 = text2 + "Lv_" + i + ":" + Farmer.getBaseExperienceForLevel(i) + " ";
                                }
                                Monitor.Log(text2, (LogLevel)1);
                                for (int j = 0; j < player2.experiencePoints.Length; j++)
                                {
                                    Monitor.Log($"skill {j}: {player2.experiencePoints[j]}\tLv_{GetLevelForExperience(player2.experiencePoints[j])}\t{getStrOfId(j)};", (LogLevel)1);
                                }
                                if (Config.AllowSpaceCoreSkills)
                                {
                                    SpaceCoreApiUtil.printSkillLog(player2);
                                }
                                return;
                            }
                        }
                        Monitor.Log("pls enter game first.", (LogLevel)1);
                        return;
                    case "skills":
                    case "s":
                        {
                            HashSet<int> hashSet = new HashSet<int> { 0, 1, 2, 3, 4 };
                            if (Config.ExtraSkills != null)
                            {
                                CollectionExtensions.AddRange(hashSet, Config.ExtraSkills.AsEnumerable());
                            }
                            string text = "share skill ids: ";
                            foreach (int item in hashSet)
                            {
                                text = text + item + " ";
                            }
                            Monitor.Log(text, (LogLevel)1);
                            if (Config.AllowSpaceCoreSkills && Context.IsWorldReady)
                            {
                                Farmer player = Game1.player;
                                if (player != null)
                                {
                                    SpaceCoreApiUtil.printSkillIdLog(player);
                                }
                            }
                            return;
                        }
                }
            }
            Monitor.Log(ccDocumentation, (LogLevel)1);
        }
        catch (Exception)
        {
        }
    }

    public static string getStrOfId(int skillId)
    {
        return skillId switch
        {
            0 => "farming",
            1 => "fishing",
            2 => "foraging",
            3 => "mining",
            4 => "combat",
            5 => "*luck",
            _ => "*",
        };
    }

    public static int GetBaseExperienceForLevel(int level)
    {
        if (vppApi != null && vppApi.LevelExperiences != null && level <= vppApi.LevelExperiences.Length)
        {
            return vppApi.LevelExperiences[level - 1]; // careful: arrays are 0-based
        }

        return Farmer.getBaseExperienceForLevel(level);
    }

    public static int GetMaxLevel()
    {
        return maxLevel;
    }

    public static int GetLevelForExperience(int points)
    {
        for (int lvl = GetMaxLevel(); lvl >= 1; lvl--)
        {
            if (points >= GetBaseExperienceForLevel(lvl))
                return lvl;
        }
        return 0;
    }

    public static bool shareExperience(Farmer player)
    {
        int baseExperienceForLevel = GetBaseExperienceForLevel(GetMaxLevel());
        HashSet<int> hashSet = new HashSet<int> { 0, 1, 2, 3, 4 };
        if (Config.ExtraSkills != null)
        {
            CollectionExtensions.AddRange(hashSet, Config.ExtraSkills.AsEnumerable());
        }
        int num = 0;
        int num2 = 0;
        List<string> list = new List<string>();
        List<string> list2 = new List<string>();
        foreach (int item in hashSet)
        {
            if (player.experiencePoints.Length > item)
            {
                int num3 = baseExperienceForLevel - player.experiencePoints[item];
                if (num3 > 0)
                {
                    num2 += num3;
                    list2.Add("id_" + item);
                }
                else
                {
                    num -= num3;
                    list.Add("id_" + item);
                }
            }
        }
        if (Config.AllowSpaceCoreSkills)
        {
            List<Tuple<string, int, int>> experienceAndLevelsForCustomSkill = SpaceCoreApiUtil.GetExperienceAndLevelsForCustomSkill(player);
            if (experienceAndLevelsForCustomSkill != null && experienceAndLevelsForCustomSkill.Count > 0)
            {
                foreach (Tuple<string, int, int> item2 in experienceAndLevelsForCustomSkill)
                {
                    int num4 = item2.Item3 < 10 ? Config.SpaceCoreSkillNeedExperience : 0;
                    if (num4 > 0)
                    {
                        num2 += num4;
                        list2.Add("sc_" + item2.Item1);
                    }
                    else
                    {
                        num -= num4;
                        list.Add("sc_" + item2.Item1);
                    }
                }
            }
        }
        num = (int)Math.Round(num * Config.ShareConversionPercent / 100f);
        bool flag = num2 > 0 && num > 0;
        if (flag)
        {
            if (printLog)
            {
                ModInstance.Monitor.Log($"shareExperience need:{num2} share:{num}({Config.ShareConversionPercent}%)", (LogLevel)1);
            }
            if (num > num2)
            {
                foreach (string item3 in list2)
                {
                    changeExperiencePoints(player, item3, baseExperienceForLevel - getExperiencePoints(player, item3), add: true);
                }
                list.Sort((x, y) => getExperiencePoints(player, x) - getExperiencePoints(player, y));
                int num5 = num2;
                int num6 = list.Count;
                foreach (string item4 in list)
                {
                    int num7 = num5 / num6;
                    int num8 = getExperiencePoints(player, item4) - baseExperienceForLevel;
                    if (num8 - num7 >= 0)
                    {
                        changeExperiencePoints(player, item4, num7, add: false);
                        num5 -= num7;
                    }
                    else
                    {
                        changeExperiencePoints(player, item4, num8, add: false);
                        num5 -= num8;
                    }
                    num6--;
                }
            }
            else
            {
                foreach (string item5 in list)
                {
                    changeExperiencePoints(player, item5, getExperiencePoints(player, item5) - baseExperienceForLevel, add: false);
                }
                list2.Sort((x, y) => getExperiencePoints(player, y) - getExperiencePoints(player, x));
                int num9 = num;
                int num10 = list2.Count;
                foreach (string item6 in list2)
                {
                    int num11 = num9 / num10;
                    int num12 = baseExperienceForLevel - getExperiencePoints(player, item6);
                    if (num12 - num11 >= 0)
                    {
                        changeExperiencePoints(player, item6, num11, add: true);
                        num9 -= num11;
                    }
                    else
                    {
                        changeExperiencePoints(player, item6, num12, add: true);
                        num9 -= num12;
                    }
                    num10--;
                }
            }
        }
        return flag;
    }

    private static void changeExperiencePoints(Farmer player, string key, int xp, bool add)
    {
        if (key.StartsWith("id_"))
        {
            int num = int.Parse(key.Substring("id_".Length));
            if (add)
            {
                // Don't add to mastery experience
                Game1.stats.Decrement("MasteryExp", (uint)Math.Max(1, (num == 0) ? (xp / 2) : xp));
                // But do add the experience to the skills
                player.gainExperience(num, xp);
                return;
            }
            NetArray<int, NetInt> experiencePoints = player.experiencePoints;
            int num2 = num;
            experiencePoints[num2] -= xp;
        }
        else if (key.StartsWith("sc_"))
        {
            string skill = key.Substring("sc_".Length);
            int amt = add ? xp : xp * -1;
            SpaceCoreApiUtil.AddExperienceForCustomSkill(player, skill, amt);
        }
    }

    private static int getExperiencePoints(Farmer player, string key)
    {
        if (key.StartsWith("id_"))
        {
            int num = int.Parse(key.Substring("id_".Length));
            return player.experiencePoints[num];
        }
        if (key.StartsWith("sc_"))
        {
            string skill = key.Substring("sc_".Length);
            if (SpaceCoreApiUtil.GetLevelForCustomSkill(player, skill) >= GetMaxLevel())
            {
                return GetBaseExperienceForLevel(GetMaxLevel());
            }
            return GetBaseExperienceForLevel(GetMaxLevel()) - Config.SpaceCoreSkillNeedExperience;
        }
        return 0;
    }
}
