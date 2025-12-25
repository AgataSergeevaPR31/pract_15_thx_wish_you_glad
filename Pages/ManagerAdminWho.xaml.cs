using Microsoft.EntityFrameworkCore;
using pract_15.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace pract_15.Pages
{
    public partial class ManagerAdminWho : Page
    {
        private Pr15Context _context;
        private ObservableCollection<Product> _allProducts = new ObservableCollection<Product>();
        private ICollectionView _productsView = null!;

        public ManagerAdminWho()
        {
            InitializeComponent();

            // ВАЖНО: Создаем новый контекст каждый раз
            CreateNewContext();
            LoadData();
        }

        // Метод для создания нового контекста (очищает кэш)
        private void CreateNewContext()
        {
            // Закрываем старый контекст если есть
            if (_context != null)
            {
                try { _context.Dispose(); } catch { }
            }

            // Создаем новый
            _context = new Pr15Context();

            // Отключаем кэширование для свежих данных
            _context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        private void LoadData()
        {
            try
            {
                // ОЧИЩАЕМ перед загрузкой
                _allProducts.Clear();

                // ГРУЗИМ ВСЕ ДАННЫЕ ЗАНОВО
                var products = _context.Products
                    .AsNoTracking() // НЕ КЭШИРУЕМ!
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .ToList();

                // Грузим теги отдельным запросом
                var allProductTags = _context.ProductTags
                    .AsNoTracking()
                    .Include(pt => pt.Tag)
                    .ToList();

                // Собираем продукты с тегами
                foreach (var product in products)
                {
                    // Находим теги для этого продукта
                    var productTags = allProductTags
                        .Where(pt => pt.ProductId == product.Id)
                        .ToList();

                    // Создаем копию продукта с тегами
                    var productWithTags = new Product
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        Stock = product.Stock,
                        Rating = product.Rating,
                        CreatedAt = product.CreatedAt,
                        CategoryId = product.CategoryId,
                        BrandId = product.BrandId,
                        Category = product.Category,
                        Brand = product.Brand,
                        ProductTags = productTags
                    };

                    _allProducts.Add(productWithTags);
                }

                // ОБНОВЛЯЕМ ПРЕДСТАВЛЕНИЕ
                _productsView = CollectionViewSource.GetDefaultView(_allProducts);
                ProductsItemsControl.ItemsSource = _productsView;

                // ОБНОВЛЯЕМ КОМБО-БОКСЫ
                var categories = _context.Categories.AsNoTracking().ToList();
                CategoryComboBox.ItemsSource = categories;
                CategoryComboBox.DisplayMemberPath = "Name";

                var brands = _context.Brands.AsNoTracking().ToList();
                BrandComboBox.ItemsSource = brands;
                BrandComboBox.DisplayMemberPath = "Name";

                UpdateCounters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // ПЕРЕЗАГРУЖАЕМ ДАННЫЕ КАЖДЫЙ РАЗ
            CreateNewContext();
            LoadData();
        }

        private void ProductBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is Border border && border.DataContext is Product product)
            {
                NavigationService?.Navigate(new ProductsMan(product));
            }
        }

        private void UpdateCounters()
        {
            if (_productsView != null)
            {
                TotalCountText.Text = $"Всего товаров: {_allProducts.Count}";
                DisplayedCountText.Text = $"Показано: {_productsView.Cast<object>().Count()}";
            }
        }

        private void ApplyFilters()
        {
            if (_productsView == null) return;

            _productsView.Filter = obj =>
            {
                if (obj is not Product product) return false;

                // Поиск по названию
                if (!string.IsNullOrEmpty(SearchBox.Text) &&
                    !string.IsNullOrEmpty(product.Name) &&
                    !product.Name.ToLower().Contains(SearchBox.Text.ToLower()))
                    return false;

                // Фильтр по категории
                if (CategoryComboBox.SelectedItem is Category selectedCategory &&
                    product.CategoryId != selectedCategory.Id)
                    return false;

                // Фильтр по бренду
                if (BrandComboBox.SelectedItem is Brand selectedBrand &&
                    product.BrandId != selectedBrand.Id)
                    return false;

                // Фильтр по цене
                if (!string.IsNullOrEmpty(PriceFrom.Text) &&
                    double.TryParse(PriceFrom.Text, out double from) &&
                    product.Price < from)
                    return false;

                if (!string.IsNullOrEmpty(PriceTo.Text) &&
                    double.TryParse(PriceTo.Text, out double to) &&
                    product.Price > to)
                    return false;

                return true;
            };

            UpdateCounters();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BrandComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void PriceFrom_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void PriceTo_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_productsView == null || SortComboBox.SelectedItem == null) return;

            _productsView.SortDescriptions.Clear();
            var selectedItem = (ComboBoxItem)SortComboBox.SelectedItem;
            string sortTag = selectedItem.Tag?.ToString() ?? "";

            switch (sortTag)
            {
                case "Name":
                    _productsView.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
                    break;
                case "PriceAsc":
                    _productsView.SortDescriptions.Add(new SortDescription("Price", ListSortDirection.Ascending));
                    break;
                case "PriceDesc":
                    _productsView.SortDescriptions.Add(new SortDescription("Price", ListSortDirection.Descending));
                    break;
                case "StockAsc":
                    _productsView.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Ascending));
                    break;
                case "StockDesc":
                    _productsView.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Descending));
                    break;
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CategoryComboBox.SelectedIndex = -1;
            BrandComboBox.SelectedIndex = -1;
            PriceFrom.Text = "";
            PriceTo.Text = "";
            SortComboBox.SelectedIndex = -1;

            if (_productsView != null)
            {
                _productsView.Filter = null;
                _productsView.SortDescriptions.Clear();
                UpdateCounters();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ProdEdit());
        }

        private void ManageCategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CategoriesMan());
        }

        private void ManageTagsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new TagsMan());
        }

        private void ManageBrandsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new BrandsMan());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Login());
        }

        // ДОБАВЬ ЭТОТ МЕТОД ДЛЯ ОБНОВЛЕНИЯ
        public void RefreshData()
        {
            CreateNewContext();
            LoadData();
        }
    }
}