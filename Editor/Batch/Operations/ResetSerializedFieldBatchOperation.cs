using System.Collections.Generic;
using UnityEditor;
using DW256.ScriptableObjectManager.Core;
using System.Linq;

namespace DW256.ScriptableObjectManager.Batch
{
    internal sealed class ResetSerializedFieldBatchOperation
        : IBatchOperation, IBatchOperationUI, IBatchOperationValidation
    {
        public string Name => "Reset Serialized Field";
        public string Description =>
            "Resets a serialized field (by name) to its default value.";

        private string _fieldPath;

        private string[] _availableFields;
        private int _fieldIndex = -1;
        private IReadOnlyCollection<AssetEntry> _lastTargets;

        public void DrawUI()
        {
            RebuildFieldList(_lastTargets);

            if (_availableFields == null || _availableFields.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    "No common serialized fields across selected assets.",
                    MessageType.Info);
                return;
            }

            _fieldIndex = EditorGUILayout.Popup(
                "Field",
                _fieldIndex,
                _availableFields);

            _fieldPath = _availableFields[_fieldIndex];
        }

        public bool CanExecute(IReadOnlyCollection<AssetEntry> targets)
        {
            _lastTargets = targets;

            if (_fieldIndex < 0 || string.IsNullOrEmpty(_fieldPath))
                return false;

            foreach (var entry in targets)
            {
                if (entry?.Instance == null)
                    return false;
            }

            return true;
        }

        public void Execute(IReadOnlyCollection<AssetEntry> targets)
        {
            foreach (var entry in targets)
            {
                if (entry?.Instance == null)
                    continue;

                var so = new SerializedObject(entry.Instance);
                var prop = so.FindProperty(_fieldPath);
                if (prop == null)
                    continue;

                ResetProperty(prop);
                so.ApplyModifiedProperties();
            }
        }

        public string GetValidationMessage(IReadOnlyCollection<AssetEntry> targets)
        {
            if (string.IsNullOrWhiteSpace(_fieldPath))
                return "Field name is required.";

            foreach (var entry in targets)
            {
                if (entry?.Instance == null)
                    return "Invalid asset entry.";

                var so = new SerializedObject(entry.Instance);
                if (so.FindProperty(_fieldPath) == null)
                    return $"Field '{_fieldPath}' not found on {entry.Instance.name}.";
            }

            return null;
        }

        private static void ResetProperty(SerializedProperty prop)
        {
            switch (prop.propertyType)
            {
                case SerializedPropertyType.Integer:
                    prop.intValue = default;
                    break;
                case SerializedPropertyType.Boolean:
                    prop.boolValue = default;
                    break;
                case SerializedPropertyType.Float:
                    prop.floatValue = default;
                    break;
                case SerializedPropertyType.String:
                    prop.stringValue = string.Empty;
                    break;
                case SerializedPropertyType.ObjectReference:
                    prop.objectReferenceValue = null;
                    break;
                case SerializedPropertyType.Enum:
                    prop.enumValueIndex = 0;
                    break;
            }
        }

        private void RebuildFieldList(IReadOnlyCollection<AssetEntry> targets)
        {
            if (targets == null || targets.Count == 0)
            {
                _availableFields = null;
                _fieldIndex = -1;
                return;
            }

            if (ReferenceEquals(_lastTargets, targets) && _availableFields != null)
                return;

            _lastTargets = targets;

            HashSet<string> common = null;

            foreach (var entry in targets)
            {
                if (entry?.Instance == null)
                    return;

                var so = new SerializedObject(entry.Instance);
                var it = so.GetIterator();

                var fields = new HashSet<string>();
                while (it.NextVisible(true))
                    fields.Add(it.propertyPath);

                common = common == null
                    ? fields
                    : new HashSet<string>(common.Intersect(fields));
            }

            _availableFields = common?.OrderBy(f => f).ToArray();
            _fieldIndex = _availableFields != null && _availableFields.Length > 0 ? 0 : -1;
        }
    }
}
