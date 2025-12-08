using VContainer.Unity;

namespace Service
{
    public class UserService : IStartable
    {
        private int levelID = 1;

        public int GetUserLevel()
        {
            return levelID;
        }

        public void SetUserLevel(int level)
        {
            levelID = level;
        }

        public void Start()
        {
            
        }
    }
}