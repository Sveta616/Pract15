using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class ProductWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;

        public ProductWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            ProductsGrid.ItemsSource = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                .ToList();
        }

        private void AddNewProductButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ProductEditWindow(null);
            editWindow.Owner = this;
            editWindow.ShowDialog();
            LoadProducts();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var product = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.ProductTags)
                        .ThenInclude(pt => pt.Tag)
                    .FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    var editWindow = new ProductEditWindow(product);
                    editWindow.Owner = this;
                    editWindow.ShowDialog();
                    LoadProducts();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var result = MessageBox.Show("Удалить товар?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == id);
                    if (product != null)
                    {
                        //удаляем связанные записи из ProductTags
                        var productTags = db.ProductTags.Where(pt => pt.ProductId == id).ToList();
                        db.ProductTags.RemoveRange(productTags);

                        //даляем товар
                        db.Products.Remove(product);
                        db.SaveChanges();
                        LoadProducts();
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