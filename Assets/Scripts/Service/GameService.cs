using System;
using Cysharp.Threading.Tasks;
using Event;
using Game;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class GameService : IGameService, IStartable, IDisposable
    {
        private CubeFactory _cubeFactory;
        private readonly IEventMap _eventMap;

        [Inject]
        public GameService(CubeFactory cubeFactory, IEventMap eventMap)
        {
            _cubeFactory = cubeFactory;
            _eventMap = eventMap;
            Init();
        }

        public void Init()
        {
            _cubeFactory.SpawnRandomCube().Forget();
        }

        public void Register()
        {
            _eventMap.Subscribe<NextLevel>(OnNextLevel);
        }


        public void UnRegister()
        {
            _eventMap.UnSubscribe<NextLevel>(OnNextLevel);
        }

        public void Start()
        {
            Register();
        }

        public void Dispose()
        {
            UnRegister();
        }

        private async void OnNextLevel(NextLevel nextLevel)
        {
            await NextLevel();
        }

        private async UniTask NextLevel()
        {
            await _cubeFactory.CubesClear();

            await _cubeFactory.SpawnRandomCube();
        }
    }

    public interface IGameService
    {
        void Init();
        void Register();
        void UnRegister();
    }
}