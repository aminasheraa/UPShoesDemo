using ShoesDemo;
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
using System.Windows.Shapes;

namespace ShoesDemo.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrderWindow.xaml
    /// </summary>
    public partial class AddEditOrderWindow : Window
    {
        public User currentuser { get; set; }

        private Order selectedOrder;
        public AddEditOrderWindow(Order order, User user)
        {
            InitializeComponent();
            selectedOrder = order;
            Load();
        }

        private void Load()
        {
            OrderStatusCB.ItemsSource = Core.Context.Status.ToList();

            if (selectedOrder != null)
            {
                TitleTB.Text = "Редактирование заказа";
                ArticulTB.Text = selectedOrder.ArticleNumber;
                OrderStatusCB.SelectedItem = selectedOrder.Status;
                AddressTB.Text = selectedOrder.PickUpPoint.Address;
                DateOfOrderDP.SelectedDate = selectedOrder.DateOfOrder;
                DateOfDeliveryDP.SelectedDate = selectedOrder.DateOfDelivery;
            }
        }


        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticulTB.Text) && selectedOrder != null)
            {
                MessageBox.Show("Введите артикул заказа!");
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTB.Text))
            {
                MessageBox.Show("Введите адрес пункта выдачи!");
                return;
            }

            if (OrderStatusCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа!");
                return;
            }

            if (DateOfOrderDP.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа!");
                return;
            }

            if (DateOfDeliveryDP.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату доставки!");
                return;
            }

            if (DateOfDeliveryDP.SelectedDate.Value < DateOfOrderDP.SelectedDate.Value)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var pickupPoint = Core.Context.PickUpPoint.FirstOrDefault(p => p.Address.ToLower() == AddressTB.Text.Trim().ToLower());

            if (pickupPoint == null)
            {
                MessageBox.Show("Пункта выдачи с таким адресом не существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (selectedOrder != null)
            {
                selectedOrder.ArticleNumber = ArticulTB.Text;
                selectedOrder.StatusID = OrderStatusCB.SelectedIndex + 1;
                selectedOrder.PickUpPoint.Address = AddressTB.Text;
                selectedOrder.DateOfOrder = DateOfOrderDP.SelectedDate.Value;
                selectedOrder.DateOfDelivery = DateOfDeliveryDP.SelectedDate.Value;

            }

            else
            {
                // переменная последнего заказа, чтобы потом из неё брать код для следующего заказа
                var lastOrder = Core.Context.Order.OrderByDescending(o => o.Code).FirstOrDefault();

                string newCode = "001";

                if (lastOrder != null)
                {
                    int lastCode = Convert.ToInt32(lastOrder.Code);
                    newCode = (lastCode + 1).ToString("D3");
                }

                // добавление нового заказа, не создаём связь orderproduct, поэтому артикул нулл
                Order newOrder = new Order
                {
                    DateOfOrder = DateOfOrderDP.SelectedDate.Value,
                    DateOfDelivery = DateOfDeliveryDP.SelectedDate.Value,
                    PickUpPointID = Core.Context.PickUpPoint.Where(p => p.Address == AddressTB.Text).Select(a => a.ID).FirstOrDefault(),
                    UserID = Core.CurrentUser.ID,
                    ArticleNumber = ArticulTB.Text,
                    Code = newCode,
                    StatusID = OrderStatusCB.SelectedIndex + 1
                };

                Core.Context.Order.Add(newOrder);
                MessageBox.Show("Успешно добавлен новый заказ!");
            }
            Core.Context.SaveChanges();

            this.Close();
        }


        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

}
