using System.Collections.Generic;
using ScriptableObject;
using UnityEngine;

namespace Event
{
    public struct GoalDataChanged
    {
        public GridPlaceableType Type;
        public int GoalCount;
        public List<Vector3> UIpositions;
    }
}