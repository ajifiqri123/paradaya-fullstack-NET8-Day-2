using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace WebAppMVC.Attributes
{
    public class NoNumericCharactersAttribute : ValidationAttribute
    {
        public NoNumericCharactersAttribute()
        {
            ErrorMessage = "Nama tidak boleh mengandung karakter angka.";
        }

        public override bool IsValid(object? value)
        {
            // Handle null values
            if (value == null)
                return true;

            // Convert to string
            string stringValue = value.ToString() ?? string.Empty;

            // Handle empty strings
            if (string.IsNullOrEmpty(stringValue))
                return true;

            // Check if any character is a digit
            return !stringValue.Any(char.IsDigit);
        }
    }
}