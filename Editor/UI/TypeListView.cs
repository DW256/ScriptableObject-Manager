using System;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class TypeListView
    {
        public static void Draw(
            AssetIndex index,
            ref Type selectedType,
            ref AssetEntry selectedEntry)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(220));

            foreach (var type in index.Types)
            {
                var isSelected = type == selectedType;

                if (GUILayout.Toggle(isSelected, type.Name, "Button"))
                {
                    if (!isSelected)
                    {
                        selectedType = type;
                        selectedEntry = null;
                    }
                }
            }

            EditorGUILayout.EndVertical();
        }
    }
}
