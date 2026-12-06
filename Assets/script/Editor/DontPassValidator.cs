using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DontPass.EditorTools
{
    /// <summary>
    /// Scans every scene in Build Settings plus the game data assets for missing scripts,
    /// broken references and empty Inspector slots on DON'T PASS components.
    /// Menu: DON'T PASS / Validate Project.
    /// </summary>
    public static class DontPassValidator
    {
        // Fields that are allowed to stay empty by design.
        private static readonly HashSet<string> Optional = new HashSet<string>
        {
            "LampFlicker.target", "LampFlicker.litSprite", "LampFlicker.unlitSprite", "LampFlicker.darkOverlay",
        };

        [MenuItem("DON'T PASS/Validate Project", priority = 1)]
        public static void Validate()
        {
            var report = new StringBuilder();
            int issues = 0, objects = 0;
            string startScene = SceneManager.GetActiveScene().path;

            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (!entry.enabled) continue;
                var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    {
                        objects++;
                        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                        if (missing > 0)
                        {
                            issues++;
                            report.AppendLine($"{scene.name}/{PathOf(t)}: {missing} missing script(s)");
                        }
                        foreach (var comp in t.GetComponents<Component>())
                        {
                            if (comp != null) Check(comp, $"{scene.name}/{PathOf(t)}", report, ref issues);
                        }
                    }
                }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:CharacterData t:DayConfig t:BagData", new[] { "Assets/Data" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                objects++;
                if (asset != null) Check(asset, path, report, ref issues);
            }

            var audio = AssetDatabase.LoadAssetAtPath<AudioManager>("Assets/Resources/AudioManager.prefab");
            if (audio == null)
            {
                issues++;
                report.AppendLine("Assets/Resources/AudioManager.prefab is missing");
            }
            else
            {
                Check(audio, "Resources/AudioManager.prefab", report, ref issues);
            }

            System.IO.File.WriteAllText("Logs/DontPassValidation.txt",
                issues == 0 ? $"OK: {objects} objects checked, 0 issues." : $"{issues} issue(s)\n{report}");
            if (issues == 0)
                Debug.Log($"[DON'T PASS] Validation passed: {objects} objects checked, 0 missing scripts, 0 broken or empty references.");
            else
                Debug.LogWarning($"[DON'T PASS] Validation found {issues} issue(s):\n{report}");

            if (!string.IsNullOrEmpty(startScene)) EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
        }

        private static void Check(Object o, string where, StringBuilder report, ref int issues)
        {
            var type = o.GetType();
            bool ours = type.Namespace == "DontPass";
            var so = new SerializedObject(o);
            var p = so.GetIterator();
            while (p.NextVisible(true))
            {
                if (p.propertyType != SerializedPropertyType.ObjectReference || p.name == "m_Script") continue;
                if (ours && p.name.StartsWith("m_")) continue;
                if (p.objectReferenceValue != null) continue;

                bool broken = p.objectReferenceEntityIdValue.IsValid();
                if (broken)
                {
                    issues++;
                    report.AppendLine($"{where} [{type.Name}.{p.propertyPath}]: broken reference (asset deleted?)");
                    continue;
                }
                if (!ours) continue;

                string key = $"{type.Name}.{p.name}";
                if (Optional.Contains(key)) continue;
                if (o is CharacterData cd && p.name == "enragedSprite" && !cd.isAnomaly) continue;

                issues++;
                report.AppendLine($"{where} [{type.Name}.{p.propertyPath}]: empty (None)");
            }
        }

        private static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (var x = t; x != null; x = x.parent) parts.Insert(0, x.name);
            return string.Join("/", parts);
        }
    }
}
