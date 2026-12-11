using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        private Product selectedProduct;
        public AddEditProductWindow(Product product)
        {
            InitializeComponent();
            selectedProduct = product;
            string defaultImage = System.IO.Path.GetFullPath(@"..\..\Images\picture.png");
            ProductImagePath.Source = new BitmapImage(new Uri(defaultImage, UriKind.Absolute));
            perfImagePathTB.Text = defaultImage; CategoryCB.ItemsSource = Core.Context.Category.ToList();
            CategoryCB.ItemsSource = Core.Context.Category.ToList();
            ProviderCB.ItemsSource = Core.Context.Provider.ToList();

            if (selectedProduct != null)
            {
                TitleTB.Text = "Редактирование товара";
                if (!string.IsNullOrEmpty(selectedProduct.Image))
                {
                    ProductImagePath.Source = new BitmapImage(new Uri(selectedProduct.Image, UriKind.RelativeOrAbsolute));
                }
                NameTB.Text = selectedProduct.Shoe.Name;
                ArticulTB.Text = selectedProduct.ArticleNumber;
                CategoryCB.SelectedItem = selectedProduct.Category;
                DescriptionTB.Text = selectedProduct.Description;
                ManufacturerTB.Text = selectedProduct.Manufacturer.Name;
                ProviderCB.SelectedItem = selectedProduct.Provider;
                PriceTB.Text = selectedProduct.Price.ToString();
                UnitTB.Text = selectedProduct.Unit.ToString();
                QuantityTB.Text = selectedProduct.Quantity.ToString();
                DiscountTB.Text = selectedProduct.Discount.ToString();
                perfImagePathTB.Text = selectedProduct.Image;

            }
        }


        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticulTB.Text) ||
                string.IsNullOrWhiteSpace(NameTB.Text) ||
                string.IsNullOrWhiteSpace(DescriptionTB.Text) ||
                string.IsNullOrWhiteSpace(ManufacturerTB.Text) ||
                string.IsNullOrWhiteSpace(PriceTB.Text) ||
                string.IsNullOrWhiteSpace(UnitTB.Text) ||
                string.IsNullOrWhiteSpace(QuantityTB.Text) ||
                string.IsNullOrWhiteSpace(DiscountTB.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (CategoryCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию товара!");
                return;
            }

            if (ProviderCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика!");
                return;
            }

            var manufacturer = Core.Context.Manufacturer.FirstOrDefault(m => m.Name.ToLower() == ManufacturerTB.Text.Trim().ToLower());

            if (manufacturer == null)
            {
                MessageBox.Show("Производитель с таким названием не существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var shoe = Core.Context.Shoe.FirstOrDefault(m => m.Name.ToLower() == ManufacturerTB.Text.Trim().ToLower());

            if (shoe == null)
            {
                MessageBox.Show("Товара с таким названием не существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            decimal price;
            int quantity;
            int discount;

            if (!decimal.TryParse(PriceTB.Text, out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену товара!");
                return;
            }

            if (!int.TryParse(QuantityTB.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество товара!");
                return;
            }

            if (!int.TryParse(DiscountTB.Text, out discount) ||
                discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100!");
                return;
            }

            Product newProduct = null;

            if (selectedProduct != null)
            {
                selectedProduct.ArticleNumber = ArticulTB.Text.Trim();
                selectedProduct.Image = perfImagePathTB.Text;
                selectedProduct.ShoeID = shoe.ID;
                selectedProduct.CategoryID = ((Category)CategoryCB.SelectedItem).ID;
                selectedProduct.Description = DescriptionTB.Text.Trim();
                selectedProduct.ManufacturerID = manufacturer.ID;
                selectedProduct.ProviderID = ((Provider)ProviderCB.SelectedItem).ID;
                selectedProduct.Price = price;
                selectedProduct.Unit = UnitTB.Text.Trim();
                selectedProduct.Discount = discount;
            }
            else
            {
                newProduct = new Product
                {
                    Image = perfImagePathTB.Text,
                    ArticleNumber = ArticulTB.Text.Trim(),
                    ShoeID = shoe.ID,
                    CategoryID = ((Category)CategoryCB.SelectedItem).ID,
                    Description = DescriptionTB.Text.Trim(),
                    ManufacturerID = manufacturer.ID,
                    ProviderID = ((Provider)ProviderCB.SelectedItem).ID,
                    Price = price,
                    Unit = UnitTB.Text.Trim(),
                    Discount = discount
                };

                Core.Context.Product.Add(newProduct);
            }

            Core.Context.SaveChanges();

            int productId = selectedProduct != null ? selectedProduct.ID : newProduct.ID;

            var sizes = Core.Context.Size.ToList();

            if (sizes.Count == 0)
            {
                MessageBox.Show("В таблице размеров нет записей!");
                return;
            }

            var oldSizes = Core.Context.ProductSize.Where(ps => ps.ProductID == productId).ToList();

            foreach (var item in oldSizes)
            {
                Core.Context.ProductSize.Remove(item);
            }

            int countPerSize = quantity / sizes.Count;
            int remainder = quantity % sizes.Count;

            for (int i = 0; i < sizes.Count; i++)
            {
                ProductSize productSize = new ProductSize
                {
                    ProductID = productId,
                    SizeID = sizes[i].ID,
                    Quantity = countPerSize + (i < remainder ? 1 : 0)
                };

                Core.Context.ProductSize.Add(productSize);
            }

            Core.Context.SaveChanges();

            MessageBox.Show("Товар успешно сохранён!");

            Core.Context.SaveChanges();

            this.Close();
        }



        private void SelectImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                string imagesFolder = System.IO.Path.GetFullPath(@"..\..\Images\");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = System.IO.Path.GetExtension(dialog.FileName);
                string fileName = Guid.NewGuid().ToString() + extension;
                string destinationPath = System.IO.Path.Combine(imagesFolder, fileName);

                File.Copy(dialog.FileName, destinationPath);

                perfImagePathTB.Text = destinationPath;


                BitmapImage bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(destinationPath, UriKind.Absolute);
                bitmap.EndInit();

                ProductImagePath.Source = bitmap;
            }
        }


        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
