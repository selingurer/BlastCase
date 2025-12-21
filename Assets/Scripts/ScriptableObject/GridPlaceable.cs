using System;
using System.Collections.Generic;

namespace ScriptableObject
{
    using UnityEngine;

    public enum GridPlaceableType
    {
        BlueCube = 0,
        RedCube = 1,
        GreenCube = 2,
        PurpleCube = 3,
        YellowCube = 4,
        Balloon = 5,
        Rocket = 6,
        Particle = 7,
        Duck = 8,
    }

    [Serializable]
    public struct GridObject
    {
        public GameObject prefab;
        public GridPlaceableType type;
    }

    [CreateAssetMenu(fileName = "GridPlaceable", menuName = "ScriptableObject/GridPlaceable")]
    public class GridPlaceable : ScriptableObject
    {
        public List<GridObject> GridObjects;
    }
}