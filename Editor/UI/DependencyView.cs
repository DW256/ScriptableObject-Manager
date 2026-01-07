using UnityEditor;
using DW256.ScriptableObjectManager.Core;
using DW256.ScriptableObjectManager.Reflection;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class DependencyView
    {
        public static void Draw(AssetEntry entry, DependencyGraph graph)
        {
            if (entry == null || graph == null)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Dependencies", EditorStyles.boldLabel);

            EditorGUILayout.LabelField("References Out:");
            foreach (var dep in graph.GetReferencesOut(entry))
                EditorGUILayout.LabelField($"- {dep.Instance.name}");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("References In:");
            foreach (var dep in graph.GetReferencesIn(entry))
                EditorGUILayout.LabelField($"- {dep.Instance.name}");
        }
    }
}
