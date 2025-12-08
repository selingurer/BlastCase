using System.Collections.Generic;
using Controller;
using Game;
using ScriptableObject;
using VContainer;
using UnityEngine;
using VContainer.Unity;
using Object = UnityEngine.Object;
public class TilePool : IStartable
{
    private const int INITIAL_SIZE = 50;
    private Dictionary<GridPlaceableType, Queue<IGridPlaceable>> pools = new Dictionary<GridPlaceableType, Queue<IGridPlaceable>>();
    private Transform poolParent;
    private GridPlaceable placeablesData;
    
    [Inject]
    public TilePool(GridPlaceable gridPlaceable, IGridService gridService)
    {
        placeablesData = gridPlaceable;
        this.poolParent = gridService.GridTransform;
        CreatePool();
    }

    private void CreatePool()
    {
        foreach (var tp in placeablesData.GridObjects)
        {
            var component = tp.prefab.GetComponent<IGridPlaceable>();
            if (component == null)
            {
                Debug.LogError($"{tp.prefab.name} does not implement IGridPlaceable!");
                continue;
            }

            var type = component.GetType();
            if (!pools.ContainsKey(type))
                pools[type] = new Queue<IGridPlaceable>();

            for (int i = 0; i < INITIAL_SIZE; i++)
            {
                IGridPlaceable obj = Object.Instantiate(tp.prefab, poolParent).GetComponent<IGridPlaceable>();
                objAsGameObject(obj).SetActive(false);
                pools[type].Enqueue(obj);
            }
        }
    }
    public IGridPlaceable Get(GridPlaceableType goalType)
    {
        var match = placeablesData.GridObjects.Find(x => x.type == goalType);
        if (match.prefab == null)
        {
            Debug.LogError($"Prefab not found for GoalType: {goalType}");
            return null;
        }
        
        IGridPlaceable temp = match.prefab.GetComponent<IGridPlaceable>();
        if (temp == null)
        {
            Debug.LogError($"Prefab {match.prefab.name} does not implement IGridPlaceable");
            return null;
        }

        
        GridPlaceableType type = temp.GetType();
        
        if (!pools.ContainsKey(type))
            pools[type] = new Queue<IGridPlaceable>();

        var pool = pools[type];
        
        if (pool.Count == 0)
        {
            var obj = Object.Instantiate(match.prefab, poolParent)
                .GetComponent<IGridPlaceable>();

            (obj as MonoBehaviour).gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
        
        var element = pool.Dequeue();
        var go = (element as MonoBehaviour).gameObject;

        go.SetActive(true);

        return element;
    }



    public void Return(IGridPlaceable tile)
    {
        objAsGameObject(tile).SetActive(false);
        tileAsTransform(tile).SetParent(poolParent);

        var type = tile.GetType();
        if (!pools.ContainsKey(type))
            pools[type] = new Queue<IGridPlaceable>();

        pools[type].Enqueue(tile);
    }

    private GameObject objAsGameObject(IGridPlaceable obj) => (obj as MonoBehaviour).gameObject;
    private Transform tileAsTransform(IGridPlaceable obj) => (obj as MonoBehaviour).transform;
    public void Start()
    {
       
    }
}

