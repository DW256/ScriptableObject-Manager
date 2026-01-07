using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.UI
{
    internal static class InspectorView
    {
        public static void Draw(AssetEntry entry)
        {
            if (entry == null)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Inspector", EditorStyles.boldLabel);

            var so = new SerializedObject(entry.Instance);
            so.Update();

            var iterator = so.GetIterator();
            var enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                using (new EditorGUI.DisabledScope(iterator.name == "m_Script"))
                {
                    EditorGUILayout.PropertyField(iterator, true);
                }
            }

            so.ApplyModifiedProperties();
        }
    }
}
