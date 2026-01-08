using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Batch
{
    public static class BatchFieldUtility
    {
        private static readonly Dictionary<Type, List<FieldInfo>> _cache = new();

        public static IReadOnlyList<FieldInfo> GetValidSerializedFields(Type type)
        {
            if (type == null)
                return Array.Empty<FieldInfo>();

            if (_cache.TryGetValue(type, out var cached))
                return cached;

            var fields = new List<FieldInfo>();
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            foreach (var field in type.GetFields(flags))
            {
                if (!IsValidField(field))
                    continue;

                fields.Add(field);
            }

            _cache[type] = fields;
            return fields;
        }

        private static bool IsValidField(FieldInfo field)
        {
            // exclude readonly / const
            if (field.IsInitOnly || field.IsLiteral)
                return false;

            // exclude arrays & lists
            if (field.FieldType.IsArray)
                return false;

            if (field.FieldType.IsGenericType &&
                field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
                return false;

            // exclude Unity internals
            if (field.Name.StartsWith("m_"))
                return false;

            if (field.DeclaringType != null &&
                field.DeclaringType.Namespace != null &&
                field.DeclaringType.Namespace.StartsWith("Unity"))
                return false;

            // must be serialized
            if (field.IsPublic)
                return true;

            return field.GetCustomAttribute<SerializeField>() != null;
        }
    }
}
