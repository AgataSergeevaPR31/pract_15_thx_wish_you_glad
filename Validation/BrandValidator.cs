using pract_15.Models;
using System.Collections.Generic;

namespace pract_15.Validation
{
    public static class BrandValidator
    {
        public static List<string> Validate(Brand brand)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(brand.Name))
                errors.Add("Название бренда обязательно");

            return errors;
        }
    }
}