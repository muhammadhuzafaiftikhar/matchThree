using System.Collections.Generic;
using Match3.Abstract;
using Match3.Board;
using Match3.Gems;
using Match3.Matching;
using Match3.ScriptableObjects;
using Match3.Visual;
using UnityEngine;

namespace Match3.SpecialGems
{
    public class SpecialGemFactory : MonoBehaviour
    {
        [SerializeField] private Board.Board board;
        [SerializeField] private BoardInitializer boardInitializer;

        private SpecialGemDefinition[] _specialDefinitions;

        public void Initialize(Board.Board targetBoard, BoardInitializer initializer,
            SpecialGemDefinition[] definitions)
        {
            board = targetBoard;
            boardInitializer = initializer;
            _specialDefinitions = definitions;
        }

        public void TryCreateSpecialFromMatch(MatchResult match)
        {
            SpecialGemType type = DetermineSpecialType(match);
            if (type == SpecialGemType.None) return;

            Vector2Int pivot = match.Pivot;
            var gem = board.GetGem(pivot.x, pivot.y);
            if (gem == null) return;

            // Get the gem definition for this color
            var definition = gem.Definition;
            var color = gem.Color;

            // Remove pivot from match positions so it doesn't get destroyed
            match.Positions.Remove(pivot);

            // Destroy current gem at pivot
            if (gem.gameObject != null)
                Destroy(gem.gameObject);
            board.ClearGem(pivot.x, pivot.y);

            // Create special gem
            CreateSpecialGem(type, definition, pivot.x, pivot.y, match.IsHorizontal);
        }

        private SpecialGemType DetermineSpecialType(MatchResult match)
        {
            switch (match.Shape)
            {
                case MatchShape.Line4:
                    return match.IsHorizontal ? SpecialGemType.StripedVertical : SpecialGemType.StripedHorizontal;
                case MatchShape.LShape:
                case MatchShape.TShape:
                    return SpecialGemType.Wrapped;
                case MatchShape.Line5:
                    return SpecialGemType.ColorBomb;
                default:
                    return SpecialGemType.None;
            }
        }

        public BaseGem CreateSpecialGem(SpecialGemType type, GemDefinition colorDef, int x, int y, bool isHorizontal = true)
        {
            var go = new GameObject($"Special_{type}_{x}_{y}");
            go.transform.position = board.GridToWorld(x, y);
            go.transform.SetParent(boardInitializer.GemContainer);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 1;

            // Add overlay renderer
            var overlayGo = new GameObject("Overlay");
            overlayGo.transform.SetParent(go.transform);
            overlayGo.transform.localPosition = Vector3.zero;
            var overlaySr = overlayGo.AddComponent<SpriteRenderer>();
            overlaySr.sortingOrder = 2;

            BaseSpecialGem specialGem = null;
            SpecialGemDefinition specialDef = FindSpecialDefinition(type);

            switch (type)
            {
                case SpecialGemType.StripedHorizontal:
                case SpecialGemType.StripedVertical:
                    var striped = go.AddComponent<StripedGem>();
                    striped.SetDirection(type == SpecialGemType.StripedHorizontal);
                    specialGem = striped;
                    // Generate striped sprite
                    sr.sprite = DefaultSpriteGenerator.GenerateStripedSprite(colorDef.defaultColor,
                        type == SpecialGemType.StripedHorizontal);
                    break;

                case SpecialGemType.Wrapped:
                    specialGem = go.AddComponent<WrappedGem>();
                    sr.sprite = DefaultSpriteGenerator.GenerateWrappedSprite(colorDef.defaultColor);
                    break;

                case SpecialGemType.ColorBomb:
                    specialGem = go.AddComponent<ColorBombGem>();
                    sr.sprite = DefaultSpriteGenerator.GenerateColorBombSprite();
                    break;
            }

            if (specialGem != null)
            {
                // Use reflection or a setup method to assign the serialized fields
                SetupSpriteRenderers(specialGem, sr, overlaySr);
                specialGem.Initialize(colorDef, x, y);
                if (specialDef != null)
                    specialGem.SetSpecialDefinition(specialDef);
                board.SetGem(x, y, specialGem);
            }

            return specialGem;
        }

        private void SetupSpriteRenderers(BaseSpecialGem gem, SpriteRenderer main, SpriteRenderer overlay)
        {
            // Access the protected fields through the serialized field system
            var mainField = typeof(BaseGem).GetField("spriteRenderer",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var overlayField = typeof(BaseGem).GetField("overlayRenderer",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            mainField?.SetValue(gem, main);
            overlayField?.SetValue(gem, overlay);
        }

        private SpecialGemDefinition FindSpecialDefinition(SpecialGemType type)
        {
            if (_specialDefinitions == null) return null;
            foreach (var def in _specialDefinitions)
            {
                if (def != null && def.specialType == type) return def;
            }
            return null;
        }
    }
}
