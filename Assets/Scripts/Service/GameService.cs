using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class GameService : IGameService , IStartable
    {
        ILevelService levelService;

        [Inject]
        public GameService(ILevelService levelService)
        {
            this.levelService = levelService;
            Init();
        }

        public void Init()
        {
            levelService.CreateLevel();
        }

        public void Start()
        {
            
        }
    }

    public interface IGameService
    {
        void Init();
    }
}