using System.Collections.Generic;

namespace DW256.ScriptableObjectManager.Validation
{
    public interface IValidationRule
    {
        IEnumerable<ValidationResult> Validate(ValidationContext context);
    }
}
