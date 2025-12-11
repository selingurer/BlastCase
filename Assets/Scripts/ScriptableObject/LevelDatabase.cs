namespace ScriptableObject
{
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(menuName = "ScriptableObject/LevelDatabase")]
    public class LevelDatabase : ScriptableObject
    {
        public List<LevelConfig> Levels;

        
        public LevelDatabase Copy()
        {
            LevelDatabase clone = Instantiate(this);
            
            clone.Levels = new List<LevelConfig>();
        
            foreach (var lvl in Levels)
            {
                clone.Levels.Add(lvl.Clone());
            }

            return clone;
        }
    }
}