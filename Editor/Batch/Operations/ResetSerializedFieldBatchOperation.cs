using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Batch
{
    internal sealed class ResetSerializedFieldBatchOperation
        : IBatchOperation, IBatchOperationUI
    {
        public string Name => "Reset Serialized Field";
        public string Description =>
            "Resets a serialized field (by name) to its default value.";

        private string _fieldPath;

        private FieldInfo[] _fields;
        private int _fieldIndex = -1;
        private IReadOnlyCollection<AssetEntry> _lastTargets;
        private Type _cachedType;

        public void DrawUI()
        {
            if (_lastTargets == null || _lastTargets.Count == 0)
                return;

            // enforce mixed-type strict
            if (HasMixedTypes(_lastTargets))
            {
                EditorGUILayout.HelpBox(
                    "Mixed asset types are not supported for this operation.",
                    MessageType.Warning);
                return;
            }

            var type = _lastTargets.First().Instance.GetType();
            if (_cachedType != type)
            {
                _cachedType = type;
                _fields = BatchFieldUtility
                    .GetValidSerializedFields(type)
                    .ToArray();
                _fieldIndex = _fields.Length > 0 ? 0 : -1;
                _fieldPath = _fields.Length > 0 ? _fields[0].Name : null;
            }

            if (_fields == null || _fields.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    "No valid serialized fields found.",
                    MessageType.Info);
                return;
            }

            var names = _fields.Select(f => f.Name).ToArray();
            _fieldIndex = EditorGUILayout.Popup("Field", _fieldIndex, names);
            _fieldPath = _fields[_fieldIndex].Name;
        }

        public bool CanExecute(IReadOnlyCollection<AssetEntry> targets)
        {
            if (targets == null || targets.Count == 0)
                return false;

            _lastTargets = targets;

            if (HasMixedTypes(targets))
                return false;

            return !string.IsNullOrEmpty(_fieldPath);
        }

        public void Execute(IReadOnlyCollection<AssetEntry> targets)
        {
            foreach (var entry in targets)
            {
                var instance = entry?.Instance;
                if (instance == null)
                    continue;

                var field = instance.GetType()
                    .GetField(_fieldPath, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (field == null)
                    continue;

                Undo.RecordObject(instance, Name);

                object defaultValue = field.FieldType.IsValueType
                    ? Activator.CreateInstance(field.FieldType)
                    : null;

                field.SetValue(instance, defaultValue);
                EditorUtility.SetDirty(instance);
            }
        }

        private static bool HasMixedTypes(IReadOnlyCollection<AssetEntry> targets)
        {
            Type type = null;

            foreach (var entry in targets)
            {
                var t = entry.Instance.GetType();
                if (type == null)
                    type = t;
                else if (type != t)
                    return true;
            }

            return false;
        }
    }
}
