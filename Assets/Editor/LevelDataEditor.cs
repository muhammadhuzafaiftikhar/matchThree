using Match3.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace Match3.Editor
{
    [CustomEditor(typeof(LevelData))]
    public class LevelDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var levelData = (LevelData)target;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Level Summary", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical("box");

            if (levelData.boardConfig != null)
            {
                EditorGUILayout.LabelField($"Board Size: {levelData.boardConfig.width}x{levelData.boardConfig.height}");
                EditorGUILayout.LabelField($"Gem Types: {(levelData.boardConfig.activeGems != null ? levelData.boardConfig.activeGems.Length : 0)}");
            }
            else
            {
                EditorGUILayout.HelpBox("No Board Config assigned!", MessageType.Warning);
            }

            EditorGUILayout.LabelField($"Moves: {levelData.totalMoves}");
            EditorGUILayout.LabelField($"Target Score: {levelData.targetScore:N0}");

            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Star Thresholds:");
            DrawStarBar("1 Star", levelData.oneStarScore, levelData.threeStarScore);
            DrawStarBar("2 Stars", levelData.twoStarScore, levelData.threeStarScore);
            DrawStarBar("3 Stars", levelData.threeStarScore, levelData.threeStarScore);

            EditorGUILayout.EndVertical();
        }

        private void DrawStarBar(string label, int score, int maxScore)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(60));
            float progress = maxScore > 0 ? (float)score / maxScore : 0f;
            var rect = GUILayoutUtility.GetRect(100, 16);
            EditorGUI.ProgressBar(rect, progress, $"{score:N0}");
            EditorGUILayout.EndHorizontal();
        }
    }
}
