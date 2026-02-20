using Match3.ScriptableObjects;
using Match3.Visual;
using UnityEditor;
using UnityEngine;

namespace Match3.Editor
{
    [CustomEditor(typeof(GemDefinition))]
    public class GemDefinitionEditor : UnityEditor.Editor
    {
        private Texture2D _previewTexture;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var gemDef = (GemDefinition)target;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);

            if (gemDef.gemSprite != null)
            {
                var rect = GUILayoutUtility.GetRect(64, 64);
                EditorGUI.DrawPreviewTexture(rect, gemDef.gemSprite.texture);
            }
            else
            {
                EditorGUILayout.HelpBox("No sprite assigned. A default circle will be generated at runtime using the Default Color.", MessageType.Info);

                if (GUILayout.Button("Preview Default Sprite"))
                {
                    var sprite = DefaultSpriteGenerator.GenerateCircleSprite(gemDef.defaultColor);
                    _previewTexture = sprite.texture;
                }

                if (_previewTexture != null)
                {
                    var rect = GUILayoutUtility.GetRect(64, 64);
                    EditorGUI.DrawPreviewTexture(rect, _previewTexture);
                }
            }
        }
    }
}
