using System.ComponentModel.DataAnnotations;
using Bookshelf.Dtos;

namespace Bookshelf.Validations;

[AttributeUsage(AttributeTargets.Class,  AllowMultiple = true)]
public class  MinLessThanMaxPagesValidation : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value,  ValidationContext validationContext)
    {
        if (value is not SearchBookRequestDto requestDto)
        {
            return ValidationResult.Success;
        }

        var minPages = requestDto.MinNumberOfPages;
        var maxPages = requestDto.MaxNumberOfPages;
        if (minPages.HasValue && maxPages.HasValue && minPages > maxPages)
        {
            return new ValidationResult(
                ErrorMessage = $"Minimum pages {minPages} should be less than maximum pages {maxPages}", 
                [nameof(maxPages)]);
        }
        return ValidationResult.Success;
    }
}