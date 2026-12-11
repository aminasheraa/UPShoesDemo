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
using ShoesDemo.Windows;

namespace ShoesDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage(User user)
        {
            InitializeComponent();
            Core.CurrentUser = user;
            DataContext = Core.CurrentUser;

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrderLB.ItemsSource = Core.Context.Order.ToList();
            if (Core.CurrentUser.RoleID == 1)
            {
                AddOrderBtn.Visibility = Visibility.Visible;
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage(Core.CurrentUser));
        }


        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button).DataContext as Order;

            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить этот заказ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var orderProducts = Core.Context.OrderProduct.Where(x => x.OrderID == order.ID).ToList();

                Core.Context.OrderProduct.RemoveRange(orderProducts);

                Core.Context.Order.Remove(order);

                Core.Context.SaveChanges();

                LoadOrders();

                MessageBox.Show("Заказ успешно удалён!");
            }
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            Window window = new AddEditOrderWindow(null, Core.CurrentUser);
            window.ShowDialog();
            LoadOrders();

        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();

        }

        private void OrderLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var order = OrderLB.SelectedItem as Order;

            if (order == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            AddEditOrderWindow window = new AddEditOrderWindow(order, Core.CurrentUser);
            window.ShowDialog();

            LoadOrders();
        }
    }
}
