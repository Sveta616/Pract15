using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pract15.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void VisitorButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow(false);
            mainWindow.Show();
            this.Close();
        }

        private void ManagerLoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (PinPasBox.Password == "1234")
            {
                var mainWindow = new MainWindow(true);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный пинкод", "Ошибка",
                    MessageBoxButton.OK);
                PinPasBox.Clear();
                PinPasBox.Focus();
            }
        }
    }
}
