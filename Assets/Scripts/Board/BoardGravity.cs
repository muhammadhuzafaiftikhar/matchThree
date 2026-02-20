using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.Visual;
using UnityEngine;

namespace Match3.Board
{
    public class BoardGravity : MonoBehaviour
    {
        [SerializeField] private Board board;
        [SerializeField] private BoardInitializer initializer;
        [SerializeField] private GemAnimator gemAnimator;

        public void Initialize(Board targetBoard, BoardInitializer targetInitializer, GemAnimator animator)
        {
            board = targetBoard;
            initializer = targetInitializer;
            gemAnimator = animator;
        }

        public void CollapseAndRefill(Action onComplete)
        {
            StartCoroutine(CollapseAndRefillCoroutine(onComplete));
        }

        private IEnumerator CollapseAndRefillCoroutine(Action onComplete)
        {
            // Phase 1: Collapse existing gems down
            var fallAnimations = new List<Coroutine>();
            var fallingGems = CollapseColumns();

            int animCount = fallingGems.Count;
            if (animCount > 0)
            {
                int completed = 0;
                foreach (var (gem, targetPos, distance) in fallingGems)
                {
                    gemAnimator.AnimateFall(gem, targetPos, distance, () => completed++);
                }
                while (completed < animCount) yield return null;
            }

            // Phase 2: Refill empty spaces from top
            var newGems = RefillColumns();
            int spawnCount = newGems.Count;
            if (spawnCount > 0)
            {
                int completed = 0;
                foreach (var (gem, startPos, targetPos) in newGems)
                {
                    gemAnimator.AnimateSpawnDrop(gem, startPos, targetPos, () => completed++);
                }
                while (completed < spawnCount) yield return null;
            }

            onComplete?.Invoke();
        }

        private List<(BaseGem gem, Vector3 targetPos, int distance)> CollapseColumns()
        {
            var movements = new List<(BaseGem gem, Vector3 targetPos, int distance)>();

            for (int x = 0; x < board.Width; x++)
            {
                int writeY = 0;
                // Skip to first playable cell
                while (writeY < board.Height && !board.IsCellPlayable(x, writeY)) writeY++;

                for (int readY = writeY; readY < board.Height; readY++)
                {
                    if (!board.IsCellPlayable(x, readY)) continue;
                    var gem = board.GetGem(x, readY);
                    if (gem != null)
                    {
                        if (readY != writeY)
                        {
                            board.SetGem(x, writeY, gem);
                            board.ClearGem(x, readY);
                            int distance = readY - writeY;
                            Vector3 targetPos = board.GridToWorld(x, writeY);
                            movements.Add((gem, targetPos, distance));
                        }
                        writeY++;
                        while (writeY < board.Height && !board.IsCellPlayable(x, writeY)) writeY++;
                    }
                }
            }

            return movements;
        }

        private List<(BaseGem gem, Vector3 startPos, Vector3 targetPos)> RefillColumns()
        {
            var newGems = new List<(BaseGem gem, Vector3 startPos, Vector3 targetPos)>();

            for (int x = 0; x < board.Width; x++)
            {
                int emptyCount = 0;
                for (int y = 0; y < board.Height; y++)
                {
                    if (!board.IsCellPlayable(x, y)) continue;
                    if (board.GetGem(x, y) == null)
                        emptyCount++;
                }

                if (emptyCount == 0) continue;

                int spawnIndex = 0;
                for (int y = 0; y < board.Height; y++)
                {
                    if (!board.IsCellPlayable(x, y)) continue;
                    if (board.GetGem(x, y) == null)
                    {
                        var definition = initializer.GetRandomGemDefinition();
                        Vector3 targetPos = board.GridToWorld(x, y);
                        Vector3 startPos = board.GridToWorld(x, board.Height + spawnIndex);
                        var gem = initializer.SpawnGemAtWorldPos(definition, x, y, startPos);
                        newGems.Add((gem, startPos, targetPos));
                        spawnIndex++;
                    }
                }
            }

            return newGems;
        }
    }
}
