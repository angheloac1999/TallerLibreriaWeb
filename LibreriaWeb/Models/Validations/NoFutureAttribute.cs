using System.ComponentModel.DataAnnotations;

namespace LibreriaWeb.Models.Validations
{
    public class NoFutureAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int year)
            {
                int currentYear = DateTime.Now.Year;
                if (year > currentYear)
                {
                    return new ValidationResult($"El año no puede ser mayor que el año actual ({currentYear}).");
                }
            }
            return ValidationResult.Success;
        }
    }
}
