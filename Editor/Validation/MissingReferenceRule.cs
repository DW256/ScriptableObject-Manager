using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Validation
{
    public sealed class MissingReferenceRule : IValidationRule
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            foreach (var entry in context.Index.All)
            {
                var so = new SerializedObject(entry.Instance);
                var iterator = so.GetIterator();
                var enterChildren = true;

                while (iterator.NextVisible(enterChildren))
                {
                    enterChildren = false;

                    if (iterator.propertyType != SerializedPropertyType.ObjectReference)
                        continue;

                    if (iterator.objectReferenceValue == null &&
                        iterator.objectReferenceInstanceIDValue != 0)
                    {
                        yield return new ValidationResult(
                            entry,
                            $"Missing reference: {iterator.displayName}",
                            ValidationSeverity.Error);
                    }
                }
            }
        }
    }
}
