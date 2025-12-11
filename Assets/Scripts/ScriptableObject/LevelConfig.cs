using System;
using System.Collections.Generic;

namespace ScriptableObject
{
    using UnityEngine;

    [Serializable]
    public class LevelGoalsConfig
    {
        public GridPlaceableType Type;
        public int GoalCount;
        public Sprite GoalSprite;
    }
    

    [CreateAssetMenu(menuName = "ScriptableObject/LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        public List<LevelGoalsConfig> LevelGoals;
        public int MovesCount;
        public int LevelID;

        public LevelConfig Clone()
        {
            LevelConfig clone = Instantiate(this);
            return clone;
        }
    }
}