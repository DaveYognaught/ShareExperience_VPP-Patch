using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;

namespace ShareExperience;

public class GenericModConfigMenuUtil
{
    public static void init(Mod mod)
    {
        mod.Helper.Events.GameLoop.GameLaunched += delegate
        {
            IGenericModConfigMenuApi api = mod.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (api != null)
            {
                api.Register(mod.ModManifest, delegate
                {
                    ModEntry.Config = new ModConfig();
                }, delegate
                {
                    mod.Helper.WriteConfig(ModEntry.Config);
                });
                api.AddNumberOption(mod.ModManifest, () => ModEntry.Config.ShareConversionPercent, delegate (int value)
                {
                    ModEntry.Config.ShareConversionPercent = value;
                }, () => translateMenuItem(mod.Helper, "ShareConversionPercent"), () => translateMenuItem(mod.Helper, "ShareConversionPercent", isTips: true), 0, 100, 1);
                api.AddBoolOption(mod.ModManifest, () => ModEntry.Config.IgnoreOldAccumulatedExperience, delegate (bool value)
                {
                    ModEntry.Config.IgnoreOldAccumulatedExperience = value;
                }, () => translateMenuItem(mod.Helper, "IgnoreOldAccumulatedExperience"), () => translateMenuItem(mod.Helper, "IgnoreOldAccumulatedExperience", isTips: true));
                api.AddParagraph(mod.ModManifest, () => "-----");
                api.AddParagraph(mod.ModManifest, () => translateMenuItem(mod.Helper, "LuckSkillTips"));
                api.AddBoolOption(mod.ModManifest, () => ModEntry.Config.ExtraSkills.Contains(5), delegate (bool value)
                {
                    ModEntry.Config.ExtraSkills = value ? formatToES("5") : formatToES(null);
                }, () => translateMenuItem(mod.Helper, "LuckSkill"), () => translateMenuItem(mod.Helper, "LuckSkillTips"));
                api.AddParagraph(mod.ModManifest, () => "-----");
                api.AddParagraph(mod.ModManifest, () => translateMenuItem(mod.Helper, "SCSkillTips"));
                api.AddBoolOption(mod.ModManifest, () => ModEntry.Config.AllowSpaceCoreSkills, delegate (bool value)
                {
                    ModEntry.Config.AllowSpaceCoreSkills = value;
                }, () => translateMenuItem(mod.Helper, "AllowSpaceCoreSkills"), () => translateMenuItem(mod.Helper, "SCSkillTips"));
                api.AddNumberOption(mod.ModManifest, () => ModEntry.Config.SpaceCoreSkillNeedExperience, delegate (int value)
                {
                    ModEntry.Config.SpaceCoreSkillNeedExperience = value;
                }, () => translateMenuItem(mod.Helper, "SpaceCoreSkillNeedExperience"), () => translateMenuItem(mod.Helper, "SpaceCoreSkillNeedExperience", isTips: true), 10, 1000, 10);
            }
        };
    }

    private static string formatFromES(int[] extraSkills)
    {
        if (extraSkills != null && extraSkills.Length != 0)
        {
            string text = "";
            foreach (int num in extraSkills)
            {
                text = text + num + " ";
            }
            return text;
        }
        return "";
    }

    private static int[] formatToES(string value)
    {
        List<int> list = new List<int>();
        if (value != null)
        {
            string[] array = value.Split(' ');
            string[] array2 = array;
            foreach (string text in array2)
            {
                string text2 = text.Trim();
                if (text2 != null && int.TryParse(text2, out var result))
                {
                    list.Add(result);
                }
            }
        }
        return list.ToArray();
    }

    public static string translateMenuItem(IModHelper helper, string key, bool isTips = false)
    {
        string text = key;
        text = !isTips ? "config.name." + key : "config.tips." + key;
        Translation val = helper.Translation.Get(text);
        if (val != null && val.HasValue())
        {
            return val;
        }
        return key;
    }
}
