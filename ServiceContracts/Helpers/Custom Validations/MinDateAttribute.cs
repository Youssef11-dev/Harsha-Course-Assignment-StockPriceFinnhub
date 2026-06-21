using System.ComponentModel.DataAnnotations;

public class MinDateAttribute : ValidationAttribute
{
    private readonly DateTime _minDate;

    public MinDateAttribute(string minDate)
    {
        _minDate = DateTime.Parse(minDate);
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date)
        {
            if (date < _minDate)
                return new ValidationResult($"Date must be after {_minDate:yyyy-MM-dd}");
        }

        return ValidationResult.Success;
    }
}