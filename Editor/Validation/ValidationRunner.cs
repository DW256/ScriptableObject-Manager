using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace DW256.ScriptableObjectManager.Validation
{
    public static class ValidationRunner
    {
        private static IReadOnlyList<IValidationRule> _cachedRules;

        public static IReadOnlyList<IValidationRule> Rules
        {
            get
            {
                if (_cachedRules == null)
                    _cachedRules = BuildRuleCache();

                return _cachedRules;
            }
        }

        private static IReadOnlyList<IValidationRule> BuildRuleCache()
        {
            return TypeCache.GetTypesDerivedFrom<IValidationRule>()
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .Select(t =>
                {
                    try
                    {
                        return (IValidationRule)Activator.CreateInstance(t);
                    }
                    catch
                    {
                        return null;
                    }
                })
                .Where(r => r != null)
                .ToList();
        }

        public static IEnumerable<ValidationResult> RunAll(ValidationContext context)
        {
            foreach (var rule in Rules)
            {
                if (!ValidationRuleSettings.IsEnabled(rule))
                    continue;

                IEnumerable<ValidationResult> results;

                try
                {
                    results = rule.Validate(context);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                    continue;
                }

                if (results == null)
                    continue;

                foreach (var result in results)
                    yield return result;
            }
        }

        public static void InvalidateCache()
        {
            _cachedRules = null;
        }
    }
}
