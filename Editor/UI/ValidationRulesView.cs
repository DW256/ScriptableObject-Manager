using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Validation;

namespace DW256.ScriptableObjectManager.UI
{
    internal sealed class ValidationRulesView
    {
        private Vector2 _scroll;

        public void Draw()
        {
            EditorGUILayout.LabelField("Validation Rules", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Height(140));

            foreach (var rule in ValidationRunner.Rules)
            {
                DrawRule(rule);
            }

            EditorGUILayout.EndScrollView();
        }

        private static void DrawRule(IValidationRule rule)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var enabled = ValidationRuleSettings.IsEnabled(rule);
                var newValue = EditorGUILayout.Toggle(enabled, GUILayout.Width(18));

                if (newValue != enabled)
                    ValidationRuleSettings.SetEnabled(rule, newValue);

                EditorGUILayout.LabelField(rule.GetType().Name);
            }
        }
    }
}
