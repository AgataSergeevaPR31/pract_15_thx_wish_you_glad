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

namespace pract_15.Pages
{
    public partial class User : Page
    {
        private Pr15Context _context = new Pr15Context();
        private ObservableCollection<Product> _allProducts = new ObservableCollection<Product>();
        private ICollectionView _productsView = null!;

        public User()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allProducts.Clear();
                var products = _context.Products.ToList();
                var categories = _context.Categories.ToList();
                var brands = _context.Brands.ToList();
                var productTags = _context.ProductTags.ToList();
                var tags = _context.Tags.ToList();

                foreach (var product in products)
                {
                    product.Category = categories.FirstOrDefault(c => c.Id == product.CategoryId);
                    product.Brand = brands.FirstOrDefault(b => b.Id == product.BrandId);

                    var relatedProductTags = productTags
                        .Where(pt => pt.ProductId == product.Id)
                        .ToList();

                    foreach (var productTag in relatedProductTags)
                    {
                        productTag.Tag = tags.FirstOrDefault(t => t.Id == productTag.TagId);
                        productTag.Product = product;
                    }

                    product.ProductTags = relatedProductTags;

                    _allProducts.Add(product);
                }

                _productsView = CollectionViewSource.GetDefaultView(_allProducts);
                ProductsItemsControl.ItemsSource = _productsView;

                CategoryComboBox.ItemsSource = categories;
                CategoryComboBox.DisplayMemberPath = "Name"; 

                BrandComboBox.ItemsSource = brands;
                BrandComboBox.DisplayMemberPath = "Name";

                UpdateCounters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }

        private void UpdateCounters()
        {
            TotalCountText.Text = $"Всего товаров: {_allProducts.Count}";
            DisplayedCountText.Text = $"Показано: {(_productsView?.Cast<object>().Count() ?? 0)}";
        }

        private void ApplyFilters()
        {
            if (_productsView == null) return;

            _productsView.Filter = obj =>
            {
                if (obj is not Product product) return false;

                if (!string.IsNullOrEmpty(SearchBox.Text) &&
                    !string.IsNullOrEmpty(product.Name) &&
                    !product.Name.ToLower().Contains(SearchBox.Text.ToLower()))
                    return false;

                if (CategoryComboBox.SelectedItem is Category selectedCategory &&
                    product.CategoryId != selectedCategory.Id)
                    return false;

                if (BrandComboBox.SelectedItem is Brand selectedBrand &&
                    product.BrandId != selectedBrand.Id)
                    return false;

                if (int.TryParse(PriceFrom.Text, out int from) && product.Price < from)
                    return false;
                if (int.TryParse(PriceTo.Text, out int to) && product.Price > to)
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

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Login());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData(); 
        }
    }
}