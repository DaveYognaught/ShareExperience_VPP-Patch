using System;
using System.Collections.Generic;
using StardewValley;

namespace ShareExperience;

public interface ISpaceCoreApi
{
    List<Tuple<string, int, int>> GetExperienceAndLevelsForCustomSkill(Farmer farmer);

    int GetLevelForCustomSkill(Farmer farmer, string skill);

    int GetExperienceForCustomSkill(Farmer farmer, string skill);

    void AddExperienceForCustomSkill(Farmer farmer, string skill, int amt);

    string GetDisplayNameOfCustomSkill(string skill);
}
