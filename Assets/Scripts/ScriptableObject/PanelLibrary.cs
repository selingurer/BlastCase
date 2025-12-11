using System.Collections.Generic;
using UI;

namespace ScriptableObject
{
    using UnityEngine;
    
    [CreateAssetMenu(menuName = "ScriptableObject/PanelLibrary")]
    public class PanelLibrary : ScriptableObject
    {
        public List<BasePanel> Panels = new();
    }
}