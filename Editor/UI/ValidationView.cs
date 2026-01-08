using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Validation;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal sealed class ValidationView
    {
        private Vector2 _scroll;

        // Severity filters
        private bool _showInfo = true;
        private bool _showWarning = true;
        private bool _showError = true;

        public void Draw(
            IReadOnlyList<ValidationResult> results,
            ref AssetEntry selectedEntry)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Validation Results", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            _showInfo = GUILayout.Toggle(_showInfo, "Info", EditorStyles.toolbarButton);
            _showWarning = GUILayout.Toggle(_showWarning, "Warning", EditorStyles.toolbarButton);
            _showError = GUILayout.Toggle(_showError, "Error", EditorStyles.toolbarButton);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            if (results == null || results.Count == 0)
            {
                EditorGUILayout.LabelField("No validation issues found.");
                return;
            }

            // _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Height(300));
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            foreach (var result in results)
            {
                if ((result.Severity == ValidationSeverity.Info && !_showInfo) ||
                    (result.Severity == ValidationSeverity.Warning && !_showWarning) ||
                    (result.Severity == ValidationSeverity.Error && !_showError))
                    continue;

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

            EditorGUILayout.EndScrollView();
        }

        private static void DrawSeverity(ValidationSeverity severity)
        {
            string label = severity switch
            {
                ValidationSeverity.Info => "INFO",
                ValidationSeverity.Warning => "WARN",
                ValidationSeverity.Error => "ERROR",
                _ => "?"
            };

            Color color = severity switch
            {
                ValidationSeverity.Info => Color.cyan,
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
