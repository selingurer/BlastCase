using UnityEngine;

namespace UI
{
    public class BasePanel : MonoBehaviour, IPanel
    {
        [SerializeField] private RectTransform rectTransform;
        
       
        private void Start()
        {
            FitSafeArea();
        }

        public void OnEnable()
        {
            Register();
        }

        private void OnDisable()
        {
            UnRegister();
        }

        protected virtual void Register()
        {
            
        }  
        protected virtual void UnRegister()
        {
            
        }
        public void FitSafeArea()
        {
            var safe = Screen.safeArea;

            rectTransform = GetComponent<RectTransform>();
            rectTransform.offsetMax = new Vector2(rectTransform.offsetMax.x, -safe.y);
        }
    }
}