using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Validation;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class ValidationView
    {
        public static void Draw(
            IReadOnlyList<ValidationResult> results,
            ref AssetEntry selectedEntry)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Validation Results", EditorStyles.boldLabel);

            if (results == null || results.Count == 0)
            {
                EditorGUILayout.LabelField("No validation issues found.");
                return;
            }

            foreach (var result in results)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    DrawSeverity(result.Severity);

                    if (GUILayout.Button(
                        $"{result.Asset.Instance.name}: {result.Message}",
                        EditorStyles.label))
                    {
                        selectedEntry = result.Asset;
                        EditorGUIUtility.PingObject(result.Asset.Instance);
                    }
                }
            }
        }

        private static void DrawSeverity(ValidationSeverity severity)
        {
            var label = severity switch
            {
                ValidationSeverity.Info => "INFO",
                ValidationSeverity.Warning => "WARN",
                ValidationSeverity.Error => "ERROR",
                _ => "?"
            };

            var color = severity switch
            {
                ValidationSeverity.Info => Color.gray,
                ValidationSeverity.Warning => Color.yellow,
                ValidationSeverity.Error => Color.red,
                _ => Color.white
            };

            var prev = GUI.color;
            GUI.color = color;
            GUILayout.Label(label, GUILayout.Width(60));
            GUI.color = prev;
        }
    }
}
