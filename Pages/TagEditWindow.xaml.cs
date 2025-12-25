using System.Linq;
using System.Windows;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class TagEditWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;
        private Tag currentTag;

        public TagEditWindow(Tag tag)
        {
            InitializeComponent();
            currentTag = tag;
            NameTextBox.Text = tag.Name;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название тега");
                return;
            }

            currentTag.Name = NameTextBox.Text;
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