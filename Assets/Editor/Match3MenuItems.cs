using UnityEditor;

namespace Match3.Editor
{
    public static class Match3MenuItems
    {
        [MenuItem("Tools/Match3/Scene Setup", false, 1)]
        public static void OpenSceneSetup()
        {
            Match3SceneSetup.ShowWindow();
        }

        [MenuItem("Tools/Match3/Create Default ScriptableObjects", false, 20)]
        public static void CreateDefaultSOs()
        {
            Match3SceneSetup.ShowWindow();
        }
    }
}
