using System;
using System.Collections.ObjectModel;
using System.ComponentModel; 
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.EntityFrameworkCore;
using Pract15.Service;
using Pract15.Models;
using Pract15.Pages;

namespace Pract15
{
    public partial class MainWindow : Window, INotifyPropertyChanged 
    {
        public event PropertyChangedEventHandler PropertyChanged; 

       
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ElectonicStorePr15 db = DBService.Instance.Context;
        public ObservableCollection<Product> products { get; set; } = new();
        public ICollectionView productsView { get; set; }
        public string searchQuery { get; set; } = "";
        public string filterPriceFrom { get; set; } = "";
        public string filterPriceTo { get; set; } = "";
        private Category? selectedCategory;
        private Brand? selectedBrand;

        private bool _isManager;
        public bool IsManager
        {
            get => _isManager;
            set
            {
                if (_isManager != value)
                {
                    _isManager = value;
                    Title = value ? "Окно менеджера" : "Магазин электроники";
                    OnPropertyChanged(nameof(IsManager)); 
                }
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            IsManager = false;
            InitializeData();
        }

        public MainWindow(bool isManager)
        {
            InitializeComponent();
            IsManager = isManager;

            
            var managerPanel = this.FindName("managerPanel") as StackPanel;
            if (managerPanel != null)
            {
                managerPanel.Visibility = isManager ? Visibility.Visible : Visibility.Collapsed;
            }
            var managerPanel2 = this.FindName("managerPanel2") as StackPanel;
            if (managerPanel2 != null)
            {
                managerPanel2.Visibility = isManager ? Visibility.Visible : Visibility.Collapsed;
            }

            InitializeData();
        }
        private void InitializeData()
        {
            productsView = CollectionViewSource.GetDefaultView(products);
            productsView.Filter = FilterProducts;
            DataContext = this;
        }

  
        private void Window_Activated(object sender, EventArgs e)
        {
            LoadProducts();
            LoadFilterData();
        }

       

        public void LoadProducts()
        {
            products.Clear();
            foreach (var product in db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)
                .ToList())
            {
                products.Add(product);
            }
        }

        private void LoadFilterData()
        {
            var categories = db.Categories.ToList();
            CategoryComboBox.ItemsSource = categories;
            CategoryComboBox.SelectedIndex = -1;

            var brands = db.Brands.ToList();
            BrandComboBox.ItemsSource = brands;
            BrandComboBox.SelectedIndex = -1;
        }

        public bool FilterProducts(object obj)
        {
            if (obj is not Product)
                return false;

            var product = (Product)obj;

            if (!string.IsNullOrEmpty(searchQuery) &&
                !product.Name.Contains(searchQuery, StringComparison.CurrentCultureIgnoreCase))
                return false;

            if (selectedCategory != null && product.CategoryId != selectedCategory.Id)
                return false;

            if (selectedBrand != null && product.BrandId != selectedBrand.Id)
                return false;

            if (!string.IsNullOrEmpty(filterPriceFrom) &&
                double.TryParse(filterPriceFrom, out double priceFrom) &&
                product.Price < priceFrom)
                return false;

            if (!string.IsNullOrEmpty(filterPriceTo) &&
                double.TryParse(filterPriceTo, out double priceTo) &&
                product.Price > priceTo)
                return false;

            return true;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            productsView.Refresh();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender == CategoryComboBox)
                selectedCategory = CategoryComboBox.SelectedItem as Category;
            else if (sender == BrandComboBox)
                selectedBrand = BrandComboBox.SelectedItem as Brand;

            productsView.Refresh();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (productsView == null) return;

            productsView.SortDescriptions.Clear();
            var cb = (ComboBox)sender;
            var selected = cb.SelectedItem as ComboBoxItem;

            if (selected == null) return;

            switch (selected.Tag.ToString())
            {
                case "Name":
                    productsView.SortDescriptions.Add(
                        new SortDescription("Name", ListSortDirection.Ascending));
                    break;
                case "PriceAsc":
                    productsView.SortDescriptions.Add(
                        new SortDescription("Price", ListSortDirection.Ascending));
                    break;
                case "PriceDesc":
                    productsView.SortDescriptions.Add(
                        new SortDescription("Price", ListSortDirection.Descending));
                    break;
                case "StockAsc":
                    productsView.SortDescriptions.Add(
                        new SortDescription("Stock", ListSortDirection.Ascending));
                    break;
                case "StockDesc":
                    productsView.SortDescriptions.Add(
                        new SortDescription("Stock", ListSortDirection.Descending));
                    break;
            }
            productsView.Refresh();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            searchQuery = "";
            filterPriceFrom = "";
            filterPriceTo = "";
            selectedCategory = null;
            selectedBrand = null;

            if (CategoryComboBox != null)
                CategoryComboBox.SelectedIndex = -1;
            if (BrandComboBox != null)
                BrandComboBox.SelectedIndex = -1;
            if (SortComboBox != null)
                SortComboBox.SelectedIndex = -1;

            var priceFromTextBox = FindName("PriceFromTextBox") as TextBox;
            var priceToTextBox = FindName("PriceToTextBox") as TextBox;

            if (priceFromTextBox != null)
                priceFromTextBox.Text = "";
            if (priceToTextBox != null)
                priceToTextBox.Text = "";

            if (productsView != null)
            {
                productsView.SortDescriptions.Clear();
                productsView.Refresh();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsManager)
            {

                var productWindow = new ProductWindow();
                productWindow.Owner = this;
                productWindow.ShowDialog();
                LoadProducts();

            }

            else
            {
                MessageBox.Show("Вы не менеджер");
                return;

            }
                




           
        }

        private void ManageCategoriesButton_Click(object sender, RoutedEventArgs e)
        {

            if (IsManager)
            {

                var categoryWindow = new CategoryWindow();
                categoryWindow.Owner = this;
                categoryWindow.ShowDialog();
                LoadProducts();
                LoadFilterData();

            }

            else
                return;

           
        }

        private void ManageTagsButton_Click(object sender, RoutedEventArgs e)
        {


            if (IsManager)
            {

                var tagWindow = new TagWindow();
                tagWindow.Owner = this;
                tagWindow.ShowDialog();
                LoadProducts();

            }

            else
                return;

            
        }

        private void ManageBrandsButton_Click(object sender, RoutedEventArgs e)
        {


            if (IsManager)
            {

                var brandWindow = new BrandWindow();
                brandWindow.Owner = this;
                brandWindow.ShowDialog();
                LoadProducts();
                LoadFilterData();

            }

            else
                
                return;

           
        }
    }
}