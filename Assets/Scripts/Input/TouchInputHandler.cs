using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Match3.Input
{
    public class TouchInputHandler : MonoBehaviour
    {
        [SerializeField] private Board.Board board;
        [SerializeField] private float swipeThreshold = 0.3f;

        private Camera _camera;
        private bool _isDragging;
        private Vector3 _dragStart;
        private Vector2Int _selectedGrid;
        private bool _inputEnabled = true;

        private Mouse _mouse;
        private Touchscreen _touchscreen;

        public event Action<SwapCommand> OnSwapRequested;

        public void Initialize(Board.Board targetBoard)
        {
            board = targetBoard;
            _camera = Camera.main;
        }

        public void SetInputEnabled(bool enabled)
        {
            _inputEnabled = enabled;
            if (!enabled) _isDragging = false;
        }

        private void Update()
        {
            if (!_inputEnabled || board == null) return;

            _mouse = Mouse.current;
            _touchscreen = Touchscreen.current;

            // Handle touch input
            if (_touchscreen != null && _touchscreen.primaryTouch.press.isPressed)
            {
                var touch = _touchscreen.primaryTouch;
                Vector2 screenPos = touch.position.ReadValue();

                if (touch.press.wasPressedThisFrame)
                {
                    HandlePointerDown(screenPos);
                }
                else if (_isDragging)
                {
                    HandlePointerDrag(screenPos);
                }
            }
            else if (_touchscreen != null && _touchscreen.primaryTouch.press.wasReleasedThisFrame)
            {
                _isDragging = false;
            }
            // Handle mouse input
            else if (_mouse != null)
            {
                if (_mouse.leftButton.wasPressedThisFrame)
                {
                    HandlePointerDown(_mouse.position.ReadValue());
                }
                else if (_mouse.leftButton.isPressed && _isDragging)
                {
                    HandlePointerDrag(_mouse.position.ReadValue());
                }
                else if (_mouse.leftButton.wasReleasedThisFrame)
                {
                    _isDragging = false;
                }
            }
        }

        private void HandlePointerDown(Vector2 screenPos)
        {
            Vector3 worldPos = _camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            Vector2Int gridPos = board.WorldToGrid(worldPos);

            if (!board.IsValidPosition(gridPos.x, gridPos.y)) return;
            if (!board.IsCellPlayable(gridPos.x, gridPos.y)) return;
            if (board.GetGem(gridPos.x, gridPos.y) == null) return;

            _isDragging = true;
            _dragStart = worldPos;
            _selectedGrid = gridPos;
        }

        private void HandlePointerDrag(Vector2 screenPos)
        {
            Vector3 worldPos = _camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            Vector3 delta = worldPos - _dragStart;

            if (delta.magnitude < swipeThreshold) return;

            _isDragging = false;

            // Determine swipe direction (4-directional)
            Vector2Int direction;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                direction = delta.x > 0 ? Vector2Int.right : Vector2Int.left;
            else
                direction = delta.y > 0 ? Vector2Int.up : Vector2Int.down;

            Vector2Int target = _selectedGrid + direction;

            if (!board.IsValidPosition(target.x, target.y)) return;
            if (!board.IsCellPlayable(target.x, target.y)) return;
            if (board.GetGem(target.x, target.y) == null) return;

            OnSwapRequested?.Invoke(new SwapCommand(_selectedGrid, target));
        }
    }
}
