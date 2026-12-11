using ShoesDemo;
using ShoesDemo.Pages;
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

namespace ShoesDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Заполните логин и пароль.", "Ошибка", MessageBoxButton.OK);
                return;
            }
            // поиск пользователя в бд по логину и паролю
            var user = Core.Context.User.FirstOrDefault(u => u.Login == LoginTB.Text && u.Password == PasswordBox.Password);
            if (user == null)
            {
                MessageBox.Show("Неправильный логин или пароль", "Ошибка", MessageBoxButton.OK);
                return;
            }
            Core.CurrentUser = user;
            NavigationService.Navigate(new ProductsPage(user));
        }

        private void ProductBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage(null));
        }
    }
}
