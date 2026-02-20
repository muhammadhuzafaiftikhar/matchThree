using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.Board;
using Match3.SpecialGems;
using Match3.Visual;
using UnityEngine;

namespace Match3.Matching
{
    public class MatchResolver : MonoBehaviour
    {
        [SerializeField] private Board.Board board;
        [SerializeField] private MatchDetector matchDetector;
        [SerializeField] private BoardGravity boardGravity;
        [SerializeField] private GemAnimator gemAnimator;

        private SpecialGemFactory _specialGemFactory;
        private SpecialGemActivator _specialGemActivator;

        public event Action<List<MatchResult>, int> OnMatchesResolved; // matches, cascade level
        public event Action OnCascadeComplete;

        public void Initialize(Board.Board targetBoard, MatchDetector detector,
            BoardGravity gravity, GemAnimator animator)
        {
            board = targetBoard;
            matchDetector = detector;
            boardGravity = gravity;
            gemAnimator = animator;
        }

        public void SetSpecialGemHandlers(SpecialGemFactory factory, SpecialGemActivator activator)
        {
            _specialGemFactory = factory;
            _specialGemActivator = activator;
        }

        public void ResolveCascade(Action onComplete)
        {
            StartCoroutine(CascadeCoroutine(onComplete));
        }

        public void ResolveMatches(List<MatchResult> matches, Action onComplete)
        {
            StartCoroutine(ResolveMatchesCoroutine(matches, 1, onComplete));
        }

        private IEnumerator CascadeCoroutine(Action onComplete)
        {
            int cascadeLevel = 0;

            while (true)
            {
                var matches = matchDetector.DetectAllMatches();
                if (matches.Count == 0) break;

                cascadeLevel++;
                yield return StartCoroutine(ResolveMatchesCoroutine(matches, cascadeLevel, null));

                // Gravity + refill
                bool gravityDone = false;
                boardGravity.CollapseAndRefill(() => gravityDone = true);
                while (!gravityDone) yield return null;
            }

            OnCascadeComplete?.Invoke();
            onComplete?.Invoke();
        }

        private IEnumerator ResolveMatchesCoroutine(List<MatchResult> matches, int cascadeLevel, Action onComplete)
        {
            OnMatchesResolved?.Invoke(matches, cascadeLevel);

            // Collect all gems to destroy
            var gemsToDestroy = new HashSet<Vector2Int>();
            foreach (var match in matches)
            {
                foreach (var pos in match.Positions)
                    gemsToDestroy.Add(pos);
            }

            // Create specials from match shapes before destroying
            if (_specialGemFactory != null)
            {
                foreach (var match in matches)
                {
                    _specialGemFactory.TryCreateSpecialFromMatch(match);
                }
            }

            // Activate any specials caught in the destruction
            if (_specialGemActivator != null)
            {
                var additionalDestroy = new HashSet<Vector2Int>();
                foreach (var pos in gemsToDestroy)
                {
                    var gem = board.GetGem(pos.x, pos.y);
                    if (gem is Interfaces.ISpecialActivatable special)
                    {
                        var affected = special.GetAffectedPositions(board);
                        foreach (var p in affected)
                            additionalDestroy.Add(p);
                    }
                }
                foreach (var pos in additionalDestroy)
                    gemsToDestroy.Add(pos);
            }

            // Destroy all matched gems
            int destroyCount = gemsToDestroy.Count;
            int destroyed = 0;
            foreach (var pos in gemsToDestroy)
            {
                var gem = board.GetGem(pos.x, pos.y);
                if (gem != null)
                {
                    board.ClearGem(pos.x, pos.y);
                    gemAnimator.AnimateDestroy(gem, () =>
                    {
                        if (gem != null && gem.gameObject != null)
                            Destroy(gem.gameObject);
                        destroyed++;
                    });
                }
                else
                {
                    destroyed++;
                }
            }

            while (destroyed < destroyCount) yield return null;

            onComplete?.Invoke();
        }
    }
}
