using pract_15.Models;
using System.Collections.Generic;

namespace pract_15.Validation
{
    public static class TagValidator
    {
        public static List<string> Validate(Tag tag)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(tag.Name))
                errors.Add("Название тега обязательно");

            return errors;
        }
    }
}