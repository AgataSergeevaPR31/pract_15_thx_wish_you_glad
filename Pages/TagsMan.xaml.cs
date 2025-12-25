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
    public partial class TagsMan : Page
    {
        private Pr15Context _context = new Pr15Context();
        private ObservableCollection<Tag> _allTags = new ObservableCollection<Tag>();
        private ICollectionView _tagsView = null!;
        private Dictionary<int, int> _tagProductCounts = new Dictionary<int, int>();

        public TagsMan()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var tags = _context.Tags.ToList();

                _allTags.Clear();
                foreach (var tag in tags)
                {
                    _allTags.Add(tag);
                }

                _tagsView = CollectionViewSource.GetDefaultView(_allTags);
                TagsListView.ItemsSource = _tagsView;
                LoadTagProductCounts();

                UpdateCounters();

                UpdateNoTagsPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTagProductCounts()
        {
            _tagProductCounts.Clear();

            var tagCounts = _context.ProductTags
                .GroupBy(pt => pt.TagId)
                .Select(g => new { TagId = g.Key, Count = g.Count() })
                .ToList();

            foreach (var tagCount in tagCounts)
            {
                _tagProductCounts[tagCount.TagId] = tagCount.Count; // Просто используем TagId напрямую
            }

            TagsListView.Items.Refresh();
        }
        private void UpdateCounters()
        {
            TotalTagsText.Text = $"Всего тегов: {_allTags.Count}";

            if (_tagsView != null)
            {
                int filteredCount = _tagsView.Cast<object>().Count();
                FilteredTagsText.Text = $"Показано: {filteredCount}";
            }
        }

        private void UpdateNoTagsPanel()
        {
            if (_allTags.Count == 0)
            {
                NoTagsPanel.Visibility = Visibility.Visible;
                TagsListView.Visibility = Visibility.Collapsed;
            }
            else
            {
                NoTagsPanel.Visibility = Visibility.Collapsed;
                TagsListView.Visibility = Visibility.Visible;
            }
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_tagsView == null) return;

            string searchText = SearchTextBox.Text.ToLower();

            _tagsView.Filter = obj =>
            {
                if (obj is not Tag tag) return false;

                if (string.IsNullOrEmpty(searchText)) return true;

                return tag.Name?.ToLower().Contains(searchText) ?? false;
            };

            UpdateCounters();
        }

        private void AddTagButton_Click(object sender, RoutedEventArgs e)
        {
            ShowTagEditDialog(null);
        }

        private void EditTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int tagId)
            {
                var tag = _context.Tags.Find(tagId);
                if (tag != null)
                {
                    ShowTagEditDialog(tag);
                }
            }
        }

        private void DeleteTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int tagId)
            {
                var tag = _context.Tags.Find(tagId);
                if (tag != null)
                {
                    int productCount = _tagProductCounts.ContainsKey(tagId) ? _tagProductCounts[tagId] : 0;

                    string message = productCount > 0
                        ? $"Тег '{tag.Name}' используется в {productCount} товарах.\nУдаление этого тега также удалит его из всех товаров.\nВы уверены, что хотите удалить тег?"
                        : $"Вы уверены, что хотите удалить тег '{tag.Name}'?";

                    var result = MessageBox.Show(message,
                        "Удалим?",
                        MessageBoxButton.YesNo,
                        productCount > 0 ? MessageBoxImage.Warning : MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var productTags = _context.ProductTags
                                .Where(pt => pt.TagId == tagId)
                                .ToList();
                            _context.ProductTags.RemoveRange(productTags);

                            _context.Tags.Remove(tag);
                            _context.SaveChanges();

                            MessageBox.Show("Тег успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении тега: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void ShowTagEditDialog(Tag? tag = null)
        {
            try
            {
                var editWindow = new Window
                {
                    Title = tag == null ? "Добавление нового тега" : "Редактирование тега",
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
                    Text = tag == null ? "Добавление нового тега" : "Редактирование тега",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 20)
                };
                Grid.SetRow(titleText, 0);

                if (tag != null)
                {
                    var idLabel = new TextBlock
                    {
                        Text = $"ID: {tag.Id}",
                        FontSize = 11,
                        Foreground = Brushes.Gray,
                        Margin = new Thickness(0, 0, 0, 10)
                    };
                    Grid.SetRow(idLabel, 1);
                    mainGrid.Children.Add(idLabel);
                }

                var nameLabel = new TextBlock
                {
                    Text = "Название тега:",
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameLabel, tag != null ? 2 : 1);
                mainGrid.Children.Add(nameLabel);

                var nameTextBox = new TextBox
                {
                    Name = "NameTextBox",
                    Text = tag?.Name ?? "",
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Background = Brushes.White,
                    FontSize = 14,
                    Padding = new Thickness(5),
                    Height = 30,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(nameTextBox, tag != null ? 3 : 2);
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
                Grid.SetRow(errorBorder, tag != null ? 4 : 3);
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
                Grid.SetRow(buttonPanel, tag != null ? 5 : 4);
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
                        errorText.Text = "Введите название тега";
                        errorBorder.Visibility = Visibility.Visible;
                        nameTextBox.Focus();
                        return;
                    }

                    try
                    {
                        if (tag == null)
                        {
                            var newTag = new Tag { Name = nameTextBox.Text.Trim() };
                            _context.Tags.Add(newTag);
                        }
                        else
                        {
                            tag.Name = nameTextBox.Text.Trim();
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
                    MessageBox.Show("Тег сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TagsListView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        public int GetProductCountForTag(int tagId)
        {
            return _tagProductCounts.ContainsKey(tagId) ? _tagProductCounts[tagId] : 0;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ManagerAdminWho());
        }
    }
}