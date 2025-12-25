using Microsoft.EntityFrameworkCore;
using pract_15.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pract_15.Pages
{
    public partial class ProdEdit : Page
    {
        public ProdEdit()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new Pr15Context())
                {
                    var categories = context.Categories.ToList();
                    CategoryComboBox.ItemsSource = categories;
                    CategoryComboBox.DisplayMemberPath = "Name";

                    var brands = context.Brands.ToList();
                    BrandComboBox.ItemsSource = brands;
                    BrandComboBox.DisplayMemberPath = "Name";

                    var tags = context.Tags.ToList();
                    TagsListBox.ItemsSource = tags;
                }

                PageTitle.Text = "Добавление товара";
                DeleteButton.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                string text = textBox.Text + e.Text;

                // Для цены и рейтинга - проверка на один знак после запятой
                if (sender == PriceTextBox || sender == RatingTextBox)
                {
                    // Разрешаем только цифры, точку и запятую
                    if (!char.IsDigit(e.Text, 0) && e.Text != "." && e.Text != ",")
                    {
                        e.Handled = true;
                        return;
                    }

                    // Проверяем, что точка/запятая только одна
                    if ((e.Text == "." || e.Text == ",") && (textBox.Text.Contains(".") || textBox.Text.Contains(",")))
                    {
                        e.Handled = true;
                        return;
                    }

                    // Если уже есть точка/запятая, проверяем количество знаков после нее
                    if ((textBox.Text.Contains(".") || textBox.Text.Contains(",")) &&
                        textBox.Text.Length > 0)
                    {
                        char separator = textBox.Text.Contains(".") ? '.' : ',';
                        int decimalIndex = textBox.Text.IndexOf(separator);
                        string decimalPart = textBox.Text.Substring(decimalIndex + 1);

                        // Если уже есть 2 знака после запятой - блокируем ввод
                        if (decimalPart.Length >= 2)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                }
                // Для количества товара - только целые числа
                else if (sender == StockTextBox)
                {
                    if (!char.IsDigit(e.Text, 0))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (textBox == PriceTextBox || textBox == RatingTextBox)
                {
                    // Заменяем запятую на точку для корректного парсинга
                    if (textBox.Text.Contains(","))
                    {
                        textBox.Text = textBox.Text.Replace(",", ".");
                    }
                }
            }
        }

        // Очистка ошибок при вводе
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (textBox == NameTextBox)
                    NameErrorText.Visibility = Visibility.Collapsed;
                else if (textBox == PriceTextBox)
                    PriceErrorText.Visibility = Visibility.Collapsed;
                else if (textBox == StockTextBox)
                    StockErrorText.Visibility = Visibility.Collapsed;
                else if (textBox == RatingTextBox)
                    RatingErrorText.Visibility = Visibility.Collapsed;
                else if (textBox == CreatedAtTextBox)
                    CreatedAtErrorText.Visibility = Visibility.Collapsed;
                else if (textBox == DescriptionTextBox)
                    DescriptionErrorText.Visibility = Visibility.Collapsed;
            }
        }

        // Очистка ошибок при выборе в комбобоксах
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                if (comboBox == CategoryComboBox)
                    CategoryErrorText.Visibility = Visibility.Collapsed;
                else if (comboBox == BrandComboBox)
                    BrandErrorText.Visibility = Visibility.Collapsed;
            }
        }

        private void ClearAllErrors()
        {
            NameErrorText.Visibility = Visibility.Collapsed;
            DescriptionErrorText.Visibility = Visibility.Collapsed;
            CategoryErrorText.Visibility = Visibility.Collapsed;
            BrandErrorText.Visibility = Visibility.Collapsed;
            PriceErrorText.Visibility = Visibility.Collapsed;
            StockErrorText.Visibility = Visibility.Collapsed;
            RatingErrorText.Visibility = Visibility.Collapsed;
            CreatedAtErrorText.Visibility = Visibility.Collapsed;
        }

        private void ShowError(TextBlock errorControl, string message)
        {
            errorControl.Text = message;
            errorControl.Visibility = Visibility.Visible;
        }

        private bool ValidateAllFields(out double price, out int stock, out double? rating, out DateTime? createdAt)
        {
            price = 0;
            stock = 0;
            rating = null;
            createdAt = null;

            ClearAllErrors();
            bool isValid = true;

            // 1. Проверка названия
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                ShowError(NameErrorText, "Введите название товара");
                isValid = false;
            }
            else if (NameTextBox.Text.Trim().Length > 255)
            {
                ShowError(NameErrorText, "Название не должно превышать 255 символов");
                isValid = false;
            }

            // 2. Проверка описания
            if (!string.IsNullOrWhiteSpace(DescriptionTextBox.Text) &&
                DescriptionTextBox.Text.Trim().Length > 255)
            {
                ShowError(DescriptionErrorText, "Описание не должно превышать 255 символов");
                isValid = false;
            }

            // 3. Проверка цены
            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                ShowError(PriceErrorText, "Введите цену товара");
                isValid = false;
            }
            else
            {
                string priceText = PriceTextBox.Text.Replace(",", ".");
                if (!double.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out price) || price <= 0)
                {
                    ShowError(PriceErrorText, "Введите корректную цену (положительное число больше 0)");
                    isValid = false;
                }
                else
                {
                    // Проверка на количество знаков после запятой
                    string[] priceParts = priceText.Split('.');
                    if (priceParts.Length > 1 && priceParts[1].Length > 2)
                    {
                        ShowError(PriceErrorText, "Цена должна иметь не более 2 знаков после запятой");
                        isValid = false;
                    }
                }
            }

            // 4. Проверка количества
            if (string.IsNullOrWhiteSpace(StockTextBox.Text))
            {
                ShowError(StockErrorText, "Введите количество товара");
                isValid = false;
            }
            else if (!int.TryParse(StockTextBox.Text, out stock) || stock <= 0)
            {
                ShowError(StockErrorText, "Введите корректное количество (целое положительное число больше 0)");
                isValid = false;
            }

            // 5. Проверка рейтинга
            if (!string.IsNullOrWhiteSpace(RatingTextBox.Text))
            {
                string ratingText = RatingTextBox.Text.Replace(",", ".");
                if (!double.TryParse(ratingText, NumberStyles.Any, CultureInfo.InvariantCulture, out double ratingValue))
                {
                    ShowError(RatingErrorText, "Рейтинг должен быть числом");
                    isValid = false;
                }
                else if (ratingValue < 0 || ratingValue > 5)
                {
                    ShowError(RatingErrorText, "Рейтинг должен быть числом от 0 до 5");
                    isValid = false;
                }
                else
                {
                    rating = ratingValue;

                    // Проверка на количество знаков после запятой
                    string[] ratingParts = ratingText.Split('.');
                    if (ratingParts.Length > 1 && ratingParts[1].Length > 1)
                    {
                        ShowError(RatingErrorText, "Рейтинг должен иметь не более 1 знака после запятой");
                        isValid = false;
                    }
                }
            }

            // 6. Проверка даты создания
            if (!string.IsNullOrWhiteSpace(CreatedAtTextBox.Text))
            {
                if (!DateTime.TryParse(CreatedAtTextBox.Text, out DateTime createdDate))
                {
                    ShowError(CreatedAtErrorText, "Введите корректную дату (например: 2025-12-25 или 25.12.2025)");
                    isValid = false;
                }
                else if (createdDate > DateTime.Now)
                {
                    ShowError(CreatedAtErrorText, "Дата создания не может быть в будущем");
                    isValid = false;
                }
                else
                {
                    createdAt = createdDate;
                }
            }

            // 7. Проверка категории
            if (CategoryComboBox.SelectedItem == null)
            {
                ShowError(CategoryErrorText, "Выберите категорию");
                isValid = false;
            }

            // 8. Проверка бренда
            if (BrandComboBox.SelectedItem == null)
            {
                ShowError(BrandErrorText, "Выберите бренд");
                isValid = false;
            }

            return isValid;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // ВАЛИДАЦИЯ ВСЕХ ПОЛЕЙ
                if (!ValidateAllFields(out double price, out int stock, out double? rating, out DateTime? createdAt))
                {
                    return; // Если есть ошибки - выходим
                }

                // СОЗДАЁМ ПРОДУКТ
                var product = new Product
                {
                    Name = NameTextBox.Text.Trim(),
                    Description = DescriptionTextBox.Text.Trim(),
                    Price = price,
                    Stock = stock,
                    CategoryId = (CategoryComboBox.SelectedItem as Category)?.Id,
                    BrandId = (BrandComboBox.SelectedItem as Brand)?.Id,
                    Rating = rating,
                    CreatedAt = createdAt ?? DateTime.Now
                };

                // СОБИРАЕМ ТЕГИ
                var selectedTags = TagsListBox.SelectedItems.Cast<Tag>().ToList();

                // СОХРАНЯЕМ В БАЗУ
                using (var context = new Pr15Context())
                {
                    // Добавляем продукт
                    context.Products.Add(product);
                    context.SaveChanges();

                    // Добавляем теги
                    foreach (var tag in selectedTags)
                    {
                        // Используем прямой SQL для добавления тегов
                        context.Database.ExecuteSqlRaw(
                            "INSERT INTO product_tags$ (product_id, tag_id) VALUES ({0}, {1})",
                            product.Id, tag.Id);
                    }
                }

                MessageBox.Show($"✅ Товар успешно добавлен! (ID: {product.Id})",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // ПЕРЕХОДИМ НА ГЛАВНУЮ
                NavigationService?.Navigate(new ManagerAdminWho());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Оставь пустым для добавления товара
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ManagerAdminWho());
        }
    }
}