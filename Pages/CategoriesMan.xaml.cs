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
    public partial class CategoriesMan : Page
    {
        private Pr15Context _context = new Pr15Context();
        private ObservableCollection<Category> _allCategories = new ObservableCollection<Category>();
        private ICollectionView _categoriesView = null!;
        private Dictionary<int, int> _categoryProductCounts = new Dictionary<int, int>();

        public CategoriesMan()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var categories = _context.Categories.ToList();

                _allCategories.Clear();
                foreach (var category in categories)
                {
                    _allCategories.Add(category);
                }

                _categoriesView = CollectionViewSource.GetDefaultView(_allCategories);
                CategoriesListView.ItemsSource = _categoriesView;

                LoadCategoryProductCounts();
                UpdateCounters();
                UpdateNoCategoriesPanel();
            }
            catch (Exception ex)
            {
            }
        }

        private void LoadCategoryProductCounts()
        {
            _categoryProductCounts.Clear();
            var categoryCounts = _context.Products
                .Where(p => p.CategoryId.HasValue)
                .GroupBy(p => p.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToList();

            foreach (var categoryCount in categoryCounts)
            {
                if (categoryCount.CategoryId.HasValue)
                {
                    _categoryProductCounts[categoryCount.CategoryId.Value] = categoryCount.Count;
                }
            }

            CategoriesListView.Items.Refresh();
        }

        private void UpdateCounters()
        {
            TotalCategoriesText.Text = $"Всего категорий: {_allCategories.Count}";

            if (_categoriesView != null)
            {
                int filteredCount = _categoriesView.Cast<object>().Count();
                FilteredCategoriesText.Text = $"Показано: {filteredCount}";
            }
        }

        private void UpdateNoCategoriesPanel()
        {
            if (_allCategories.Count == 0)
            {
                NoCategoriesPanel.Visibility = Visibility.Visible;
                CategoriesListView.Visibility = Visibility.Collapsed;
            }
            else
            {
                NoCategoriesPanel.Visibility = Visibility.Collapsed;
                CategoriesListView.Visibility = Visibility.Visible;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_categoriesView == null) return;

            string searchText = SearchTextBox.Text.ToLower();

            _categoriesView.Filter = obj =>
            {
                if (obj is not Category category) return false;

                if (string.IsNullOrEmpty(searchText)) return true;

                return category.Name?.ToLower().Contains(searchText) ?? false;
            };

            UpdateCounters();
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCategoryEditDialog(null);
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                var category = _context.Categories.Find(categoryId);
                if (category != null)
                {
                    ShowCategoryEditDialog(category);
                }
            }
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                var category = _context.Categories.Find(categoryId);
                if (category != null)
                {
                    int productCount = _categoryProductCounts.ContainsKey(categoryId) ? _categoryProductCounts[categoryId] : 0;

                    string message = productCount > 0
                        ? $"Категория '{category.Name}' содержит {productCount} товаров.\nСначала удалите или переместите все товары из этой категории.\nНевозможно удалить категорию, содержащую товары."
                        : $"Вы уверены, что хотите удалить категорию '{category.Name}'?";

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
                            _context.Categories.Remove(category);
                            _context.SaveChanges();

                            MessageBox.Show("Категория удалена", "Урв", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении категории: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void ShowCategoryEditDialog(Category? category = null)
        {
            try
            {
                var editWindow = new Window
                {
                    Title = category == null ? "Добавление новой категории" : "Редактирование категории",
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
                    Text = category == null ? "Добавление новой категории" : "Редактирование категории",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 20)
                };
                Grid.SetRow(titleText, 0);

                // Добавляем ID текстовый блок отдельно, если редактируем существующую категорию
                if (category != null)
                {
                    var idLabel = new TextBlock
                    {
                        Text = $"ID: {category.Id}",
                        FontSize = 11,
                        Foreground = Brushes.Gray,
                        Margin = new Thickness(0, 0, 0, 10)
                    };
                    Grid.SetRow(idLabel, 1);
                    mainGrid.Children.Add(idLabel);
                }

                var nameLabel = new TextBlock
                {
                    Text = "Название категории:",
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameLabel, category != null ? 2 : 1);
                mainGrid.Children.Add(nameLabel);

                var nameTextBox = new TextBox
                {
                    Name = "NameTextBox",
                    Text = category?.Name ?? "",
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Background = Brushes.White,
                    FontSize = 14,
                    Padding = new Thickness(5),
                    Height = 30,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameTextBox, category != null ? 3 : 2);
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
                Grid.SetRow(errorBorder, category != null ? 4 : 3);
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
                Grid.SetRow(buttonPanel, category != null ? 5 : 4);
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
                        errorText.Text = "Введите название категории";
                        errorBorder.Visibility = Visibility.Visible;
                        nameTextBox.Focus();
                        return;
                    }

                    try
                    {
                        if (category == null)
                        {
                            var newCategory = new Category { Name = nameTextBox.Text.Trim() };
                            _context.Categories.Add(newCategory);
                        }
                        else
                        {
                            category.Name = nameTextBox.Text.Trim();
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
                    MessageBox.Show("Категория сохранена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CategoriesListView_LoadingRow(object sender, DataGridRowEventArgs e)
        {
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

        private void CategoriesListView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ManagerAdminWho());
        }
    }
}