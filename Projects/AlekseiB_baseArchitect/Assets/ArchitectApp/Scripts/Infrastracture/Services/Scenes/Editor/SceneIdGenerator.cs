using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ArchitectApp.Infrastracture
{
    public static class SceneIdGenerator
    {
        private const string OutputPath = "Assets/ArchitectApp/Scripts/Infrastracture/Services/Scenes/SceneId.cs";
        private const string MenuPath = "ArchitectApp/Generate SceneId Enum";

        [MenuItem(MenuPath)]
        public static void Generate()
        {
            List<SceneEntry> entries = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => new SceneEntry(ToEnumName(scene.path), ToSceneName(scene.path)))
                .ToList();

            if (entries.Count == 0)
            {
                Debug.LogWarning($"[{nameof(SceneIdGenerator)}] Build Settings contains no enabled scenes.");
            }

            string content = BuildFileContent(entries);
            string directory = Path.GetDirectoryName(OutputPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(OutputPath, content, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(OutputPath);
            Debug.Log($"[{nameof(SceneIdGenerator)}] Generated {entries.Count} scene identifiers into {OutputPath}.");
        }

        private static string ToSceneName(string scenePath)
        {
            return Path.GetFileNameWithoutExtension(scenePath);
        }

        private static string ToEnumName(string scenePath)
        {
            return ToPascalCase(Path.GetFileNameWithoutExtension(scenePath));
        }

        private static string ToPascalCase(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "_";
            }

            var builder = new StringBuilder();
            bool capitalizeNext = true;

            foreach (char character in value)
            {
                if (char.IsLetterOrDigit(character))
                {
                    builder.Append(capitalizeNext ? char.ToUpperInvariant(character) : character);
                    capitalizeNext = false;
                }
                else
                {
                    capitalizeNext = true;
                }
            }

            string result = builder.ToString();
            if (result.Length == 0)
            {
                return "_";
            }

            if (char.IsDigit(result[0]))
            {
                result = "_" + result;
            }

            return result;
        }

        private static string BuildFileContent(IReadOnlyList<SceneEntry> entries)
        {
            var builder = new StringBuilder();

            builder.AppendLine("using System;");
            builder.AppendLine();
            builder.AppendLine("namespace ArchitectApp.Infrastracture");
            builder.AppendLine("{");
            builder.AppendLine("    public enum SceneId");
            builder.AppendLine("    {");

            for (int i = 0; i < entries.Count; i++)
            {
                builder.Append("        ");
                builder.Append(entries[i].EnumName);
                if (i < entries.Count - 1)
                {
                    builder.Append(',');
                }

                builder.AppendLine();
            }

            builder.AppendLine("    }");
            builder.AppendLine();
            builder.AppendLine("    public static class SceneIdExtensions");
            builder.AppendLine("    {");
            builder.AppendLine("        public static string ToSceneName(this SceneId sceneId)");
            builder.AppendLine("        {");
            builder.AppendLine("            switch (sceneId)");
            builder.AppendLine("            {");

            foreach (SceneEntry entry in entries)
            {
                builder.Append("                case SceneId.");
                builder.Append(entry.EnumName);
                builder.Append(": return \"");
                builder.Append(entry.SceneName);
                builder.AppendLine("\";");
            }

            builder.AppendLine("                default:");
            builder.AppendLine("                    throw new ArgumentOutOfRangeException(nameof(sceneId), sceneId, null);");
            builder.AppendLine("            }");
            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");

            return builder.ToString();
        }

        private readonly struct SceneEntry
        {
            public readonly string EnumName;
            public readonly string SceneName;

            public SceneEntry(string enumName, string sceneName)
            {
                EnumName = enumName;
                SceneName = sceneName;
            }
        }
    }
}
