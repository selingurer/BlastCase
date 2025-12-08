using ScriptableObject;

namespace Service
{
    public interface ILevelService
    {
        public void CreateLevel();
        public LevelConfig GetCurrentLevel();
        public void SetCurrentLevel(LevelConfig config);
        public void NextLevel();
    }
}