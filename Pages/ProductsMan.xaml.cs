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
    public partial class ProductsMan : Page
    {
        private Pr15Context _context = new Pr15Context();
        private Product _product;
        private List<Tag> _selectedTags = new List<Tag>();
        private bool _isEditMode = false;

        public ProductsMan()
        {
            InitializeComponent();
            _product = new Product();
            DataContext = _product;
            _isEditMode = false;
            LoadData();
        }

        public ProductsMan(Product product)
        {
            InitializeComponent();
            _product = product;
            DataContext = _product;
            _isEditMode = true;
            LoadData();
            LoadProductTags();
        }

        private void LoadData()
        {
            try
            {
                var categories = _context.Categories.ToList();
                CategoryComboBox.ItemsSource = categories;
                CategoryComboBox.DisplayMemberPath = "Name";

                var brands = _context.Brands.ToList();
                BrandComboBox.ItemsSource = brands;
                BrandComboBox.DisplayMemberPath = "Name";

                var tags = _context.Tags.ToList();
                TagsListBox.ItemsSource = tags;

                if (_isEditMode)
                {
                    PageTitle.Text = "Редактирование товара";
                    DeleteButton.Visibility = Visibility.Visible;
                }
                else
                {
                    PageTitle.Text = "Добавление товара";
                    DeleteButton.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductTags()
        {
            try
            {
                if (_product.Id > 0)
                {
                    var productTags = _context.ProductTags
                        .Where(pt => pt.ProductId == _product.Id)
                        .Include(pt => pt.Tag)
                        .ToList();

                    _selectedTags = productTags
                        .Where(pt => pt.Tag != null)
                        .Select(pt => pt.Tag!)
                        .ToList();

                    foreach (var item in TagsListBox.Items)
                    {
                        if (item is Tag tag && _selectedTags.Any(t => t.Id == tag.Id))
                        {
                            TagsListBox.SelectedItems.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тегов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
            if (string.IsNullOrWhiteSpace(_product.Name))
            {
                ShowError(NameErrorText, "Введите название товара");
                isValid = false;
            }
            else if (_product.Name.Trim().Length > 255)
            {
                ShowError(NameErrorText, "Название не должно превышать 255 символов");
                isValid = false;
            }

            // 2. Проверка описания
            if (!string.IsNullOrWhiteSpace(_product.Description) &&
                _product.Description.Trim().Length > 255)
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
                    if (priceParts.Length > 1 && priceParts[1].Length > 1)
                    {
                        ShowError(PriceErrorText, "Цена должна иметь не более 1 знаков после запятой");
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
            if (_product.CategoryId == null || _product.CategoryId == 0)
            {
                ShowError(CategoryErrorText, "Выберите категорию");
                isValid = false;
            }

            // 8. Проверка бренда
            if (_product.BrandId == null || _product.BrandId == 0)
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

                // Обновляем значения продукта
                _product.Price = price;
                _product.Stock = stock;
                _product.Rating = rating;
                if (createdAt.HasValue)
                {
                    _product.CreatedAt = createdAt;
                }

                // СОБИРАЕМ ТЕГИ
                _selectedTags = TagsListBox.SelectedItems.Cast<Tag>().ToList();

                if (_product.Id == 0)
                {
                    // ДОБАВЛЕНИЕ нового товара
                    if (!_product.CreatedAt.HasValue)
                    {
                        _product.CreatedAt = DateTime.Now;
                    }

                    _context.Products.Add(_product);
                    _context.SaveChanges();

                    // Добавляем теги
                    SaveProductTags(_product.Id);

                    MessageBox.Show($"Товар успешно добавлен!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var existingProduct = _context.Products.Find(_product.Id);
                    if (existingProduct != null)
                    {
                        existingProduct.Name = _product.Name;
                        existingProduct.Description = _product.Description;
                        existingProduct.Price = _product.Price;
                        existingProduct.Stock = _product.Stock;
                        existingProduct.Rating = _product.Rating;
                        existingProduct.CategoryId = _product.CategoryId;
                        existingProduct.BrandId = _product.BrandId;
                        if (createdAt.HasValue)
                        {
                            existingProduct.CreatedAt = createdAt;
                        }

                        _context.SaveChanges();

                        SaveProductTags(_product.Id);

                        MessageBox.Show($"Товар успешно обновлен!)",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                NavigationService?.Navigate(new ManagerAdminWho());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveProductTags(int productId)
        {
            try
            {
                var oldTags = _context.ProductTags.Where(pt => pt.ProductId == productId).ToList();
                _context.ProductTags.RemoveRange(oldTags);

                foreach (var tag in _selectedTags)
                {
                    _context.Database.ExecuteSqlRaw(
                        "INSERT INTO product_tags$ (product_id, tag_id) VALUES ({0}, {1})",
                        productId, tag.Id);
                }

                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить теги: {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_product.Id == 0) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var productToDelete = _context.Products.Find(_product.Id);
                    if (productToDelete != null)
                    {
                        var productTags = _context.ProductTags.Where(pt => pt.ProductId == _product.Id).ToList();
                        _context.ProductTags.RemoveRange(productTags);

                        _context.Products.Remove(productToDelete);
                        _context.SaveChanges();

                        MessageBox.Show("Товар успешно удален",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        NavigationService?.Navigate(new ManagerAdminWho());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении товара: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ManagerAdminWho());
        }
    }
}