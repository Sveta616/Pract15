using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class CategoryWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;

        public CategoryWindow()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            CategoriesGrid.ItemsSource = db.Categories.ToList();
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CategoryNameTextBox.Text))
            {
                MessageBox.Show("Введите название категории");
                return;
            }

            var category = new Category
            {
                Name = CategoryNameTextBox.Text
            };

            db.Categories.Add(category);
            db.SaveChanges();

            CategoryNameTextBox.Clear();
            LoadCategories();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var category = db.Categories.FirstOrDefault(c => c.Id == id);
                if (category != null)
                {
                    var editWindow = new CategoryEditWindow(category);
                    editWindow.Owner = this;
                    editWindow.ShowDialog();
                    LoadCategories();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var result = MessageBox.Show("Удалить категорию?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    var category = db.Categories.FirstOrDefault(c => c.Id == id);
                    if (category != null)
                    {
                        db.Categories.Remove(category);
                        db.SaveChanges();
                        LoadCategories();
                    }
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}