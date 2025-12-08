using System.Linq;
using Game;
using ScriptableObject;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class LevelService : ILevelService, IStartable

    {
    private UserService userService;
    private LevelDatabase levelDatabase;
    private LevelConfig currentLevel;
    private CubeFactory cubeFactory;
    private int currentLevelIndex;

    [Inject]
    public LevelService(LevelDatabase levelDatabase, UserService userService, CubeFactory cubeFactory)
    {
        this.levelDatabase = levelDatabase;
        this.userService = userService;
        this.cubeFactory = cubeFactory;
        currentLevelIndex = userService.GetUserLevel();
        SetCurrentLevel(GetCurrentLevel());
    }

    public void CreateLevel()
    {
        cubeFactory.SpawnRandomCube();
    }

    public LevelConfig GetCurrentLevel()
    {
        LevelConfig config = levelDatabase.Levels
            .FirstOrDefault(x => x.LevelID == currentLevelIndex);
        return config;
    }

    public void SetCurrentLevel(LevelConfig config)
    {
        currentLevel = config;
    }

    public void NextLevel()
    {
        currentLevelIndex++;
        userService.SetUserLevel(currentLevelIndex);
        SetCurrentLevel(GetCurrentLevel());
    }

    public void Start()
    {
        
    }
    }
}