using System.Linq;
using System.Windows;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class CategoryEditWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;
        private Category currentCategory;

        public CategoryEditWindow(Category category)
        {
            InitializeComponent();
            currentCategory = category;
            NameTextBox.Text = category.Name;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название категории");
                return;
            }

            currentCategory.Name = NameTextBox.Text;
            db.SaveChanges();

            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}