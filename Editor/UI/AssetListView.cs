using UnityEditor;
using UnityEngine;
using System.Linq;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class AssetListView
    {
        public static void Draw(
            AssetIndex index,
            System.Type selectedType,
            ScriptableObjectManagerWindow owner,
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

                bool isSelected = owner.SelectedEntries.Contains(entry);

                var style = new GUIStyle(EditorStyles.label);
                if (isSelected)
                {
                    style.normal.background = Texture2D.grayTexture;
                    style.normal.textColor = Color.white;
                }

                if (GUILayout.Button(entry.Instance.name, style))
                {
                    owner.SelectEntry(entry);
                }

            }

            EditorGUILayout.EndVertical();
        }
    }
}
