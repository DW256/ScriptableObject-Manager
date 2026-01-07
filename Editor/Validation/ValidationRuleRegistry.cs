using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Validation
{
    internal static class ValidationRuleRegistry
    {
        private static List<IValidationRule> _cachedRules;

        public static IReadOnlyList<IValidationRule> Rules
        {
            get
            {
                if (_cachedRules == null)
                    BuildCache();
                return _cachedRules;
            }
        }

        public static IEnumerable<IValidationRule> GetEnabledRules()
        {
            foreach (var rule in Rules)
            {
                if (ValidationRuleSettings.IsEnabled(rule))
                    yield return rule;
            }
        }

        public static void Invalidate()
        {
            _cachedRules = null;
        }

        private static void BuildCache()
        {
            _cachedRules = TypeCache.GetTypesDerivedFrom<IValidationRule>()
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .Select(t =>
                {
                    try
                    {
                        return (IValidationRule)Activator.CreateInstance(t);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"Failed to instantiate validation rule {t.FullName}: {ex}");
                        return null;
                    }
                })
                .Where(r => r != null)
                .ToList();
        }
    }
}
