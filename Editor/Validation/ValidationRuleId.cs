namespace DW256.ScriptableObjectManager.Validation
{
    internal static class ValidationRuleId
    {
        public static string Get(IValidationRule rule)
        {
            // Type-based identity is deterministic and editor-safe
            return rule.GetType().FullName;
        }
    }
}
