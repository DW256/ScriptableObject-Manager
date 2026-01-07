using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class AssetListView
    {
        public static void Draw(
            AssetIndex index,
            System.Type selectedType,
            ref AssetEntry selectedEntry,
            string search)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(300));

            if (selectedType == null)
            {
                EditorGUILayout.LabelField("Select a type");
                EditorGUILayout.EndVertical();
                return;
            }

            foreach (var entry in index.GetByType(selectedType))
            {
                if (!string.IsNullOrEmpty(search) &&
                    !entry.Instance.name.ToLower().Contains(search.ToLower()))
                    continue;

                var isSelected = entry == selectedEntry;

                if (GUILayout.Toggle(isSelected, entry.Instance.name, "Button"))
                {
                    selectedEntry = entry;
                }
            }

            EditorGUILayout.EndVertical();
        }
    }
}
