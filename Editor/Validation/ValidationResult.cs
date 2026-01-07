using DW256.ScriptableObjectManager.Core;

namespace DW256.ScriptableObjectManager.Validation
{
    public sealed class ValidationResult
    {
        public AssetEntry Asset { get; }
        public string Message { get; }
        public ValidationSeverity Severity { get; }

        public ValidationResult(
            AssetEntry asset,
            string message,
            ValidationSeverity severity)
        {
            Asset = asset;
            Message = message;
            Severity = severity;
        }
    }
}
