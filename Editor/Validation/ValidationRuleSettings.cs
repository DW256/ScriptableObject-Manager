using UnityEditor;

namespace DW256.ScriptableObjectManager.Validation
{
    internal static class ValidationRuleSettings
    {
        private const string KeyPrefix =
            "DW256.ScriptableObjectManager.Validation.RuleEnabled.";

        public static bool IsEnabled(IValidationRule rule)
        {
            var key = KeyPrefix + ValidationRuleId.Get(rule);
            return EditorPrefs.GetBool(key, true);
        }

        public static void SetEnabled(IValidationRule rule, bool enabled)
        {
            var key = KeyPrefix + ValidationRuleId.Get(rule);
            EditorPrefs.SetBool(key, enabled);
        }
    }
}
