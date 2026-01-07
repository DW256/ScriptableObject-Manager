using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Validation
{
    public sealed class RequiredFieldValidationRule : IValidationRule
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            foreach (var entry in context.Index.All)
            {
                var so = entry.Instance;
                if (so == null)
                    continue;

                var serializedObject = new SerializedObject(so);
                var type = so.GetType();

                foreach (var field in GetRequiredFields(type))
                {
                    var property = serializedObject.FindProperty(field.Name);
                    if (property == null)
                        continue;

                    if (IsMissing(property))
                    {
                        yield return new ValidationResult(
                            entry,
                            $"Required field '{field.Name}' is missing",
                            ValidationSeverity.Error);
                    }
                }
            }
        }

        private static bool IsMissing(SerializedProperty property)
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference)
                return property.objectReferenceValue == null;

            if (property.propertyType == SerializedPropertyType.String)
                return string.IsNullOrEmpty(property.stringValue);

            if (property.isArray && property.propertyType != SerializedPropertyType.String)
                return property.arraySize == 0;

            return false;
        }

        private static IEnumerable<FieldInfo> GetRequiredFields(System.Type type)
        {
            return type.GetFields(
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic)
                .Where(f =>
                    !f.IsStatic &&
                    f.GetCustomAttribute<RequiredAttribute>() != null);
        }
    }
}
