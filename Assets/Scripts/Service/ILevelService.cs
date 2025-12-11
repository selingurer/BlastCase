using System.Collections.Generic;
using Game;
using ScriptableObject;

namespace Service
{
    public interface ILevelService
    {
        public LevelConfig UpdateCurrentLevel();
        public void SetCurrentLevel(LevelConfig config);
        public void NextLevel();
        public LevelConfig GetCurrentLevel();
        public void MovesUpdate();
        public void CheckGoal(GridPlaceableType type, int cubeCount, List<Cube> cubes);
    }
}