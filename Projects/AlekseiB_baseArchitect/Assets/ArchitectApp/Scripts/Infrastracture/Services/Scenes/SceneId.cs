using System;

namespace ArchitectApp.Infrastracture
{
    public enum SceneId
    {
        Boot,
        Loader,
        MainMenu
    }

    public static class SceneIdExtensions
    {
        public static string ToSceneName(this SceneId sceneId)
        {
            switch (sceneId)
            {
                case SceneId.Boot: return "boot";
                case SceneId.Loader: return "loader";
                case SceneId.MainMenu: return "main_menu";
                default:
                    throw new ArgumentOutOfRangeException(nameof(sceneId), sceneId, null);
            }
        }
    }
}
