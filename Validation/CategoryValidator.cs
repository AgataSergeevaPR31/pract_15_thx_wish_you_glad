using pract_15.Models;
using System.Collections.Generic;

namespace pract_15.Validation
{
    public static class CategoryValidator
    {
        public static List<string> Validate(Category category)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(category.Name))
                errors.Add("Название категории обязательно");

            return errors;
        }
    }
}