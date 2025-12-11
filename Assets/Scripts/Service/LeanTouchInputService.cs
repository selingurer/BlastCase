using System;
using Controller;
using Game.Game.Grid;
using Lean.Touch;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class LeanTouchInputService :  IInputService, IStartable ,  IDisposable
    {
        private Vector3 fingerWorldPosition;
        private Camera camera;
        public event Action<Vector3> OnDragEnd;

     
        public void Start()
        {
            camera =  Camera.main;
            LeanTouch.OnFingerUp += HandleFingerUp;
        }
        
        private void HandleFingerUp(LeanFinger finger)
        {
            if (finger.StartedOverGui)
                return;
            
            if (LeanTouch.PointOverGui(finger.ScreenPosition))
                return;
            
            var worldPos = FastWorldPos(finger);  
            OnDragEnd?.Invoke(worldPos);
           
        }
        public Vector3 FastWorldPos(LeanFinger finger)
        {
            var ray = camera.ScreenPointToRay(finger.ScreenPosition);
            float distance = Mathf.Abs(camera.transform.position.z);
            return ray.GetPoint(distance);
        }
        
        public void Dispose()
        {
            LeanTouch.OnFingerUp -= HandleFingerUp;
        }
    }

    public interface IInputService
    {
        public event Action<Vector3> OnDragEnd;
        public Vector3 FastWorldPos(LeanFinger finger);
    }
}