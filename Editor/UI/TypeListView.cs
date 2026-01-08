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
            ScriptableObjectManagerWindow owner)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(220));

            if (index == null)
            {
                EditorGUILayout.LabelField("Index not ready", EditorStyles.miniLabel);
                EditorGUILayout.EndVertical();
                return;
            }

            foreach (var type in index.Types)
            {
                bool isSelected = type == selectedType;

                var style = new GUIStyle(EditorStyles.label);
                if (isSelected)
                {
                    style.normal.background = Texture2D.grayTexture;
                    style.normal.textColor = Color.white;
                }

                var rect = GUILayoutUtility.GetRect(
                    new GUIContent(type.Name),
                    style,
                    GUILayout.ExpandWidth(true));

                if (GUI.Button(rect, type.Name, style))
                {
                    if (!isSelected)
                    {
                        selectedType = type;
                        owner.ClearSelection();
                    }
                }
            }

            EditorGUILayout.EndVertical();
        }
    }
}
