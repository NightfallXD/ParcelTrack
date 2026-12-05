
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using ParcelTrack.Validation;

namespace ParcelTrack.Validation
{
    public class TrackingCodeAttribute : ValidationAttribute
    {
      

        public override bool IsValid(object? value)
        {
            // Allow empty values. [Required] handles those.
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return true;
            }

            // Must start with PT- followed by exactly six digits.
            return Regex.IsMatch(
                value.ToString()!,
                @"^PT-\d{6}$"
            );
        }
    }
}
