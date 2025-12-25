using pract_15.Models;
using System;
using System.Collections.Generic;

namespace pract_15.Validation
{
    public static class ProductValidator
    {
        public static List<string> Validate(Product product)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(product.Name))
                errors.Add("Название товара обязательно");

            if (product.Price == null)
                errors.Add("Цена обязательна");
            else if (product.Price < 0)
                errors.Add("Цена не может быть отрицательной");

            if (product.Stock == null)
                errors.Add("Количество обязательно");
            else if (product.Stock < 0)
                errors.Add("Количество не может быть отрицательным");

            if (product.Rating != null && (product.Rating < 0 || product.Rating > 5))
                errors.Add("Рейтинг должен быть от 0 до 5");

            if (product.CategoryId == null || product.CategoryId == 0)
                errors.Add("Выберите категорию");

            if (product.BrandId == null || product.BrandId == 0)
                errors.Add("Выберите бренд");

            return errors;
        }
    }
}