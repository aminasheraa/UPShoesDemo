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
using ShoesDemo.Windows;
using WSUniversalLib;

namespace ShoesDemo.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {

        public ProductsPage(User user)
        {
            InitializeComponent();
            Core.CurrentUser = user;
            DataContext = Core.CurrentUser;
            QuantityCB.SelectedIndex = 0;
            ProviderCB.SelectedIndex = 0;
            LoadUpdateFilters();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void LogOutBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Core.CurrentUser = null;

                NavigationService.Navigate(new AuthPage());

            }
        }

        private void LoadUpdateFilters()
        {
            // переменная для продуктов, которые потом будут фильтровать и сортировать вместе с категориями, поставщиками и производителями 
            var filtered = Core.Context.Product.Include("Category").Include("Provider").Include("Manufacturer").ToList();
            string search = SearchBox.Text.Trim().ToLower();

            if (Core.CurrentUser == null)
            {
                LogOutBtn.Visibility = Visibility.Collapsed;
                SortSP.Visibility = Visibility.Collapsed;
            }
            if (Core.CurrentUser != null)
            {
                FIO.Text = Core.CurrentUser.Name + " " + Core.CurrentUser.LastName + " " + Core.CurrentUser.FathersName;
                SortSP.Visibility = Visibility.Collapsed;
                AuthBtn.Visibility = Visibility.Collapsed;
                LogOutBtn.Visibility = Visibility.Visible;


                if (Core.CurrentUser.RoleID == 2)
                {
                    SortSP.Visibility = Visibility.Visible;
                    OrderBtn.Visibility = Visibility.Visible;

                }
                if (Core.CurrentUser.RoleID == 1)
                {
                    SortSP.Visibility = Visibility.Visible;
                    OrderBtn.Visibility = Visibility.Visible;
                    AddBtn.Visibility = Visibility.Visible;
                }

            }


            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(p => (p.Shoe.Name != null && p.Shoe.Name.ToLower().Contains(search)) || (p.Category != null && p.Category.Name != null && p.Category.Name.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) || (p.Manufacturer != null && p.Manufacturer.Name != null && p.Manufacturer.Name.ToLower().Contains(search)) ||
                    (p.Provider != null && p.Provider.Name != null && p.Provider.Name.ToLower().Contains(search)) || (p.Unit != null && p.Unit.ToLower().Contains(search))
                ).ToList();
            }


            switch (ProviderCB.SelectedIndex)
            {
                case 1:
                    filtered = filtered.Where(p => p.ProviderID == 1).ToList();
                    break;

                case 2:
                    filtered = filtered.Where(p => p.ProviderID == 2).ToList();
                    break;
            }

            switch (QuantityCB.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(p => p.Quantity).ToList();
                    break;

                case 2:
                    filtered = filtered.OrderByDescending(p => p.Quantity).ToList();
                    break;
            }



            ProductLB.ItemsSource = filtered;

        }

        private void QuantityCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadUpdateFilters();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadUpdateFilters();
        }



        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Window window = new AddEditProductWindow(null);
            window.ShowDialog();
            LoadUpdateFilters();
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage(Core.CurrentUser));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).DataContext as Product;
            Window window = new AddEditProductWindow(product);
            window.ShowDialog();
            LoadUpdateFilters();

        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).DataContext as Product;
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить этот товар?",
                           "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                bool isInOrder = Core.Context.OrderProduct.Any(op => op.ProductID == product.ID);

                if (isInOrder)
                {
                    MessageBox.Show("Невозможно удалить товар, так как он используется в заказе!", "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Core.Context.Product.Remove(product);
                Core.Context.SaveChanges();

                MessageBox.Show("Товар успешно удалён!");

                LoadUpdateFilters();
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUpdateFilters();
        }

        private void ProviderCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadUpdateFilters();

        }

        private void ProductLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var product = ProductLB.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            AddEditProductWindow window = new AddEditProductWindow(product);
            window.ShowDialog();

            LoadUpdateFilters();
        }

        private void DLLBtn_Click(object sender, RoutedEventArgs e)
        {
            Calculation calculation = new Calculation();

            Product product = Core.Context.Product.FirstOrDefault(p => p.ID == 1); // 1 - id выбранного товара, для которого производится расчёт

            if (product != null)
            {
                int result = calculation.GetQuantityForOrder(
                    product.CategoryID,
                    product.ProviderID,
                    15,
                    Convert.ToSingle(product.Price),
                    Convert.ToSingle(product.Discount)
                );

                MessageBox.Show("Необходимый объём закупки: " + result);
            }
        }
    }
}
