using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Pract15.Service;
using Pract15.Models;

namespace Pract15.Pages
{
    public partial class TagWindow : Window
    {
        private ElectonicStorePr15 db = DBService.Instance.Context;

        public TagWindow()
        {
            InitializeComponent();
            LoadTags();
        }

        private void LoadTags()
        {
            TagsGrid.ItemsSource = db.Tags.ToList();
        }

        private void AddTagButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TagNameTextBox.Text))
            {
                MessageBox.Show("Введите название тега");
                return;
            }

            var tag = new Tag
            {
                Name = TagNameTextBox.Text
            };

            db.Tags.Add(tag);
            db.SaveChanges();

            TagNameTextBox.Clear();
            LoadTags();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var tag = db.Tags.FirstOrDefault(t => t.Id == id);
                if (tag != null)
                {
                    var editWindow = new TagEditWindow(tag);
                    editWindow.Owner = this;
                    editWindow.ShowDialog();
                    LoadTags();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int id))
            {
                var result = MessageBox.Show("Удалить тег?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    var tag = db.Tags.FirstOrDefault(t => t.Id == id);
                    if (tag != null)
                    {
                        db.Tags.Remove(tag);
                        db.SaveChanges();
                        LoadTags();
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