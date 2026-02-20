using Match3.ScriptableObjects;
using UnityEngine;

namespace Match3.Visual
{
    public class CameraFramer : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float padding = 1.5f;
        [SerializeField] private float topPadding = 2.0f;

        public void FrameBoard(BoardConfig config, Vector3 boardOffset)
        {
            if (targetCamera == null)
                targetCamera = Camera.main;

            if (targetCamera == null) return;

            targetCamera.orthographic = true;

            float boardWidth = config.width * config.cellSize;
            float boardHeight = config.height * config.cellSize;

            // Center camera slightly below board center to leave room for HUD at top
            float centerX = boardOffset.x + (config.width - 1) * config.cellSize * 0.5f;
            float centerY = boardOffset.y + (config.height - 1) * config.cellSize * 0.5f - 0.5f;
            targetCamera.transform.position = new Vector3(centerX, centerY, -10f);

            // Size to fit with extra top padding for HUD
            float verticalSize = (boardHeight + padding + topPadding) * 0.5f;
            float horizontalSize = (boardWidth + padding * 2f) * 0.5f / targetCamera.aspect;

            targetCamera.orthographicSize = Mathf.Max(verticalSize, horizontalSize) + 0.5f;
        }
    }
}
