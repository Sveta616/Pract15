using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class ProductEditWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;
        private Product? currentProduct;
        private readonly bool isNewProduct;

        public ProductEditWindow(Product? product)
        {
            InitializeComponent();
            currentProduct = product;
            isNewProduct = product == null;

            LoadData();

            if (product != null)
                LoadProductData(product);
            else
                SetDefaultDate();
        }

        private void SetDefaultDate()
        {
            CreatedAtDatePicker.SelectedDate = DateTime.Today;
        }

        private void LoadData()
        {
            CategoryComboBox.ItemsSource = db.Categories.ToList();
            BrandComboBox.ItemsSource = db.Brands.ToList();
            TagsListBox.ItemsSource = db.Tags.ToList();
        }

        private void LoadProductData(Product product)
        {
            NameTextBox.Text = product.Name;
            DescriptionTextBox.Text = product.Description;
            PriceTextBox.Text = product.Price?.ToString();
            StockTextBox.Text = product.Stock?.ToString();
            RatingTextBox.Text = product.Rating?.ToString();


            if (product.CreatedAt.HasValue)
            {
                CreatedAtDatePicker.SelectedDate = product.CreatedAt.Value.Date;
            } else
            {
                CreatedAtDatePicker.SelectedDate = DateTime.Today;
            }

            if (product.CategoryId.HasValue)
                CategoryComboBox.SelectedValue = product.CategoryId.Value;

            if (product.BrandId.HasValue)
                BrandComboBox.SelectedValue = product.BrandId.Value;

            var productTags = db.ProductTags
                .Where(pt => pt.ProductId == product.Id)
                .Include(pt => pt.Tag)
                .ToList();

            if (productTags.Any())
            {
                var tagIds = productTags.Select(pt => pt.TagId).ToList();
                foreach (var tag in TagsListBox.Items)
                {
                    if (tag is Tag t && tagIds.Contains(t.Id))
                    {
                        TagsListBox.SelectedItems.Add(tag);
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название товара");
                return;
            }

            if (!double.TryParse(PriceTextBox.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            if (!double.TryParse(StockTextBox.Text, out double stock) || stock < 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            if (!double.TryParse(RatingTextBox.Text, out double rating) || rating < 0 || rating > 5)
            {
                MessageBox.Show("Введите рейтинг от 0 до 5");
                return;
            }

           
            if (!CreatedAtDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату создания");
                return;
            }

            var selectedDate = CreatedAtDatePicker.SelectedDate.Value;

           
            if (selectedDate > DateTime.Today)
            {
                MessageBox.Show("Дата создания не может быть в будущем");
                return;
            }

            if (selectedDate.Year < 2025)
            {
                MessageBox.Show("Дата создания не может быть раньше 2025 года");
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию");
                return;
            }

            if (BrandComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите бренд");
                return;
            }

            
                if (isNewProduct)
                {
                    currentProduct = new Product();
                    db.Products.Add(currentProduct);
                }

                currentProduct.Name = NameTextBox.Text;
                currentProduct.Description = DescriptionTextBox.Text;
                currentProduct.Price = price;
                currentProduct.Stock = (int?)stock;
                currentProduct.Rating = rating;
                currentProduct.CategoryId = (CategoryComboBox.SelectedItem as Category)?.Id;
                currentProduct.BrandId = (BrandComboBox.SelectedItem as Brand)?.Id;


            currentProduct.CreatedAt = selectedDate.Date;

            db.SaveChanges();

                var selectedTags = TagsListBox.SelectedItems.Cast<Tag>().ToList();

                if (currentProduct.Id > 0)
                {
                    
                    var existingProductTags = db.ProductTags
                        .Where(pt => pt.ProductId == currentProduct.Id)
                        .ToList();

                    db.ProductTags.RemoveRange(existingProductTags);
                    db.SaveChanges();
                }

                
                foreach (var tag in selectedTags)
                {
                    var productTag = new ProductTag
                    {
                        ProductId = currentProduct.Id,
                        TagId = tag.Id
                    };
                    db.ProductTags.Add(productTag);
                }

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