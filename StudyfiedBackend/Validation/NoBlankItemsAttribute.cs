using System.ComponentModel.DataAnnotations;

namespace StudyfiedBackend.Validation
{
    // Rejects a missing or empty list, and lists with empty items.
    public class NoBlankItemsAttribute : ValidationAttribute
    {
        public NoBlankItemsAttribute() : base("{0} must contain at least one item and no empty items.") { }

        public override bool IsValid(object? value)
        {
            return value is IEnumerable<string> items && items.Any() && items.All(item => !string.IsNullOrEmpty(item));
        }
    }
}
