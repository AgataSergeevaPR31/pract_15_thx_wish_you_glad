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
using System.Windows.Media;

namespace pract_15.Pages
{
    public partial class BrandsMan : Page
    {
        private Pr15Context _context = new Pr15Context();
        private ObservableCollection<Brand> _allBrands = new ObservableCollection<Brand>();
        private ICollectionView _brandsView = null!;
        private Dictionary<int, int> _brandProductCounts = new Dictionary<int, int>();

        public BrandsMan()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var brands = _context.Brands.ToList();

                _allBrands.Clear();
                foreach (var brand in brands)
                {
                    _allBrands.Add(brand);
                }

                _brandsView = CollectionViewSource.GetDefaultView(_allBrands);
                BrandsListView.ItemsSource = _brandsView;

                LoadBrandProductCounts();
                UpdateCounters();
                UpdateNoBrandsPanel();
            }
            catch (Exception ex)
            {    
            }
        }

        private void LoadBrandProductCounts()
        {
            _brandProductCounts.Clear();

            var brandCounts = _context.Products
                .Where(p => p.BrandId.HasValue)
                .GroupBy(p => p.BrandId)
                .Select(g => new { BrandId = g.Key, Count = g.Count() })
                .ToList();

            foreach (var brandCount in brandCounts)
            {
                if (brandCount.BrandId.HasValue)
                {
                    _brandProductCounts[brandCount.BrandId.Value] = brandCount.Count;
                }
            }
            BrandsListView.Items.Refresh();
        }

        private void UpdateCounters()
        {
            TotalBrandsText.Text = $"Всего брендов: {_allBrands.Count}";

            if (_brandsView != null)
            {
                int filteredCount = _brandsView.Cast<object>().Count();
                FilteredBrandsText.Text = $"Показано: {filteredCount}";
            }
        }

        private void UpdateNoBrandsPanel()
        {
            if (_allBrands.Count == 0)
            {
                NoBrandsPanel.Visibility = Visibility.Visible;
                BrandsListView.Visibility = Visibility.Collapsed;
            }
            else
            {
                NoBrandsPanel.Visibility = Visibility.Collapsed;
                BrandsListView.Visibility = Visibility.Visible;
            }
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_brandsView == null) return;

            string searchText = SearchTextBox.Text.ToLower();

            _brandsView.Filter = obj =>
            {
                if (obj is not Brand brand) return false;

                if (string.IsNullOrEmpty(searchText)) return true;

                return brand.Name?.ToLower().Contains(searchText) ?? false;
            };

            UpdateCounters();
        }

        private void AddBrandButton_Click(object sender, RoutedEventArgs e)
        {
            ShowBrandEditDialog(null);
        }

        private void EditBrand_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int brandId)
            {
                var brand = _context.Brands.Find(brandId);
                if (brand != null)
                {
                    ShowBrandEditDialog(brand);
                }
            }
        }

        private void DeleteBrand_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int brandId)
            {
                var brand = _context.Brands.Find(brandId);
                if (brand != null)
                {
                    int productCount = _brandProductCounts.ContainsKey(brandId) ? _brandProductCounts[brandId] : 0;

                    string message = productCount > 0
                        ? $"Бренд '{brand.Name}' содержит {productCount} товаров.\nСначала удалите или измените бренд у всех товаров."
                        : $"Вы уверены, что хотите удалить бренд '{brand.Name}'?";

                    MessageBoxButton buttons = productCount > 0 ? MessageBoxButton.OK : MessageBoxButton.YesNo;
                    MessageBoxImage icon = productCount > 0 ? MessageBoxImage.Warning : MessageBoxImage.Question;

                    var result = MessageBox.Show(message,
                        "Удалим?",
                        buttons,
                        icon);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            _context.Brands.Remove(brand);
                            _context.SaveChanges();

                            MessageBox.Show("Бренд удален", "Ура", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении бренда: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void ShowBrandEditDialog(Brand? brand = null)
        {
            try
            {
                var editWindow = new Window
                {
                    Title = brand == null ? "Добавление нового бренда" : "Редактирование бренда",
                    Width = 400,
                    Height = 250,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    ResizeMode = ResizeMode.NoResize,
                    Background = Brushes.White,
                    Icon = null
                };

                var mainGrid = new Grid
                {
                    Margin = new Thickness(20),
                    Background = Brushes.White
                };

                mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var titleText = new TextBlock
                {
                    Text = brand == null ? "Добавление нового бренда" : "Редактирование бренда",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 20)
                };
                Grid.SetRow(titleText, 0);

                // Добавляем ID текстовый блок отдельно, если редактируем существующий бренд
                if (brand != null)
                {
                    var idLabel = new TextBlock
                    {
                        Text = $"ID: {brand.Id}",
                        FontSize = 11,
                        Foreground = Brushes.Gray,
                        Margin = new Thickness(0, 0, 0, 10)
                    };
                    Grid.SetRow(idLabel, 1);
                    mainGrid.Children.Add(idLabel);
                }

                var nameLabel = new TextBlock
                {
                    Text = "Название бренда:",
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameLabel, brand != null ? 2 : 1);
                mainGrid.Children.Add(nameLabel);

                var nameTextBox = new TextBox
                {
                    Name = "NameTextBox",
                    Text = brand?.Name ?? "",
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Background = Brushes.White,
                    FontSize = 14,
                    Padding = new Thickness(5),
                    Height = 30,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameTextBox, brand != null ? 3 : 2);
                mainGrid.Children.Add(nameTextBox);

                var errorBorder = new Border
                {
                    Name = "ErrorBorder",
                    BorderThickness = new Thickness(0),
                    Background = new SolidColorBrush(Color.FromArgb(20, 244, 67, 54)),
                    Padding = new Thickness(5),
                    Margin = new Thickness(0, 0, 0, 10),
                    Visibility = Visibility.Collapsed
                };
                Grid.SetRow(errorBorder, brand != null ? 4 : 3);
                mainGrid.Children.Add(errorBorder);

                var errorText = new TextBlock
                {
                    Name = "ErrorText",
                    Foreground = new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap
                };
                errorBorder.Child = errorText;

                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 10, 0, 0)
                };
                Grid.SetRow(buttonPanel, brand != null ? 5 : 4);
                mainGrid.Children.Add(buttonPanel);

                var saveButton = new Button
                {
                    Content = "Сохранить",
                    Background = new SolidColorBrush(Color.FromRgb(0, 196, 180)),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    FontSize = 13,
                    Padding = new Thickness(15, 8, 15, 8),
                    Margin = new Thickness(0, 0, 10, 0),
                    Cursor = Cursors.Hand,
                    IsDefault = true,
                    Height = 32,
                    MinWidth = 100
                };

                var cancelButton = new Button
                {
                    Content = "Отмена",
                    Background = Brushes.Gray,
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(0),
                    FontSize = 13,
                    Padding = new Thickness(15, 8, 15, 8),
                    Cursor = Cursors.Hand,
                    IsCancel = true,
                    Height = 32,
                    MinWidth = 80
                };

                buttonPanel.Children.Add(saveButton);
                buttonPanel.Children.Add(cancelButton);

                editWindow.Content = mainGrid;

                saveButton.Click += (s, args) =>
                {
                    errorBorder.Visibility = Visibility.Collapsed;

                    if (string.IsNullOrWhiteSpace(nameTextBox.Text))
                    {
                        errorText.Text = "Введите название бренда";
                        errorBorder.Visibility = Visibility.Visible;
                        nameTextBox.Focus();
                        return;
                    }

                    try
                    {
                        if (brand == null)
                        {
                            var newBrand = new Brand { Name = nameTextBox.Text.Trim() };
                            _context.Brands.Add(newBrand);
                        }
                        else
                        {
                            brand.Name = nameTextBox.Text.Trim();
                        }

                        _context.SaveChanges();
                        LoadData();
                        editWindow.DialogResult = true;
                    }
                    catch (Exception ex)
                    {
                        errorText.Text = $"Ошибка при сохранении: {ex.Message}";
                        errorBorder.Visibility = Visibility.Visible;
                    }
                };

                cancelButton.Click += (s, args) =>
                {
                    editWindow.DialogResult = false;
                };

                bool? dialogResult = editWindow.ShowDialog();

                if (dialogResult == true)
                {
                    MessageBox.Show("Бренд сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private T FindVisualChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T result && (result as FrameworkElement)?.Name == childName)
                    return result;

                T childOfChild = FindVisualChild<T>(child, childName);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }

        private void UpdateProductCountsInUI()
        {
            foreach (var item in BrandsListView.Items)
            {
                if (item is Brand brand)
                {
                    var listBoxItem = BrandsListView.ItemContainerGenerator.ContainerFromItem(item) as ListViewItem;
                    if (listBoxItem != null)
                    {
                        var textBlock = FindVisualChild<TextBlock>(listBoxItem, "ProductCountText");
                        if (textBlock != null)
                        {
                            int count = _brandProductCounts.ContainsKey(brand.Id) ? _brandProductCounts[brand.Id] : 0;
                            textBlock.Text = count.ToString();
                        }
                    }
                }
            }
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateProductCountsInUI();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ManagerAdminWho());
        }
    }
}