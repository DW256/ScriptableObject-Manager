using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Reflection
{
    internal static class SerializedObjectInspector
    {
        public static IEnumerable<Object> EnumerateObjectReferences(SerializedObject serializedObject)
        {
            var iterator = serializedObject.GetIterator();
            var enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.propertyType != SerializedPropertyType.ObjectReference)
                    continue;

                var reference = iterator.objectReferenceValue;
                if (reference != null)
                    yield return reference;
            }
        }
    }
}
