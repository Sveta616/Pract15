using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class BrandWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;

        public BrandWindow()
        {
            InitializeComponent();
            LoadBrands();
        }

        private void LoadBrands()
        {
            BrandsGrid.ItemsSource = db.Brands.ToList();
        }

        private void AddBrandButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BrandNameTextBox.Text))
            {
                MessageBox.Show("Введите название бренда");
                return;
            }

            var brand = new Brand
            {
                Name = BrandNameTextBox.Text
            };

            db.Brands.Add(brand);
            db.SaveChanges();

            BrandNameTextBox.Clear();
            LoadBrands();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var brand = db.Brands.FirstOrDefault(b => b.Id == id);
                if (brand != null)
                {
                    var editWindow = new BrandEditWindow(brand);
                    editWindow.Owner = this;
                    editWindow.ShowDialog();
                    LoadBrands();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var result = MessageBox.Show("Удалить бренд?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    var brand = db.Brands.FirstOrDefault(b => b.Id == id);
                    if (brand != null)
                    {
                        db.Brands.Remove(brand);
                        db.SaveChanges();
                        LoadBrands();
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