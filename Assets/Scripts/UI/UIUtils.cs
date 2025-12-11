using UnityEngine;

namespace UI
{
    public static class UIUtils
    {
        public static Vector2 WorldToUIPosition(Vector3 worldPos, Canvas canvas)
        {
            Camera cam = null;
            if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                cam = canvas.worldCamera;

            Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            Vector2 uiPos;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPos,
                cam,
                out uiPos
            );

            return uiPos;
        }

    }
}