using System;
using System.Collections.Generic;
using UnityEngine;

namespace DW256.ScriptableObjectManager.Validation
{
    public static class ValidationRunner
    {
        public static IEnumerable<ValidationResult> RunAll(ValidationContext context)
        {
            foreach (var rule in ValidationRuleRegistry.GetEnabledRules())
            {
                IEnumerable<ValidationResult> results;

                try
                {
                    results = rule.Validate(context);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    continue;
                }

                if (results == null)
                    continue;

                foreach (var result in results)
                    yield return result;
            }
        }

        public static IReadOnlyList<IValidationRule> Rules => ValidationRuleRegistry.Rules;

        public static void InvalidateCache()
        {
            ValidationRuleRegistry.Invalidate();
        }
    }
}
