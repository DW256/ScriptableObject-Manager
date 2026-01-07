using System;
using System.Collections.Generic;
using System.Linq;

namespace DW256.ScriptableObjectManager.Validation
{
    public static class ValidationRunner
    {
        private static List<IValidationRule> _cachedRules;

        public static IReadOnlyList<IValidationRule> Rules
        {
            get
            {
                if (_cachedRules == null)
                {
                    _cachedRules = AppDomain.CurrentDomain
                        .GetAssemblies()
                        .SelectMany(a => a.GetTypes())
                        .Where(t =>
                            typeof(IValidationRule).IsAssignableFrom(t) &&
                            !t.IsAbstract &&
                            !t.IsInterface)
                        .Select(t => (IValidationRule)Activator.CreateInstance(t))
                        .ToList();
                }

                return _cachedRules;
            }
        }

        public static IEnumerable<ValidationResult> RunAll(ValidationContext context)
        {
            foreach (var rule in Rules)
            {
                foreach (var result in rule.Validate(context))
                    yield return result;
            }
        }
    }
}
