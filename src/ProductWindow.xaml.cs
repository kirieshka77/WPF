using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Stroy
{
    public partial class ProductWindow : Window
    {
        private readonly Store store;
        private readonly int id;
        private BitmapSource replacement;
        private bool remove;

        internal ProductWindow(Store data, Product product)
        {
            InitializeComponent();
            store = data;
            MaxHeight = Math.Max(480,SystemParameters.WorkArea.Height);
            User.Text = data.FullName;
            Category.ItemsSource = data.Options("categories");
            Maker.ItemsSource = data.Options("makers");
            Supplier.ItemsSource = data.Options("suppliers");
            Unit.ItemsSource = data.Options("units");
            if (product == null)
            {
                Title = Header.Text = "Добавление товара";
                DeleteButton.Visibility = Identity.Visibility = Visibility.Collapsed;
                product = new Product {Unit = "шт."};
            }
            else
            {
                Title = Header.Text = "Редактирование товара";
                id = product.Id;
                Identity.Text = "ID товара: " + id;
            }
            Sku.Text = product.Sku;
            ProductName.Text = product.Name;
            Category.SelectedItem = product.Category;
            Description.Text = product.Description;
            Maker.Text = product.Maker;
            Supplier.Text = product.Supplier;
            Unit.Text = product.Unit;
            Stock.Text = product.Stock.ToString();
            Price.Text = (product.Kopecks / 100m).ToString("F2");
            Discount.Text = product.Discount.ToString();
            Photo.Source = product.Image;
        }

        private void Choose(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Фотографии|*.png;*.jpg;*.jpeg" };
            if (dialog.ShowDialog(this) != true)
                return;
            App.TryAction(this, delegate {
                try
                {
                    replacement = Pictures.Load(dialog.FileName);
                    Photo.Source = replacement;
                    remove = false;
                }
                catch (Exception)
                {
                    throw new ArgumentException("Не удалось прочитать фото. Выберите исправный файл JPEG или PNG.");
                }
            });
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            replacement = null;
            remove = true;
            Photo.Source = Pictures.Read(null);
        }

        internal Product ReadForm()
        {
            decimal price;
            int stock, discount;
            if (!decimal.TryParse(Price.Text.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out price)
                || price < 0 || price > 99999999999m || Math.Round(price,2) != price)
                throw new ArgumentException("Укажите цену от 0 до 99 999 999 999 рублей с точностью до копейки.");
            if (!int.TryParse(Stock.Text,out stock) || stock < 0)
                throw new ArgumentException("Остаток должен быть целым числом от нуля.");
            if (!int.TryParse(Discount.Text,out discount) || discount < 0 || discount > 100)
                throw new ArgumentException("Введите скидку в целых процентах от 0 до 100.");
            return new Product {Id=id, Sku=Sku.Text.Trim().ToUpperInvariant(),Name=ProductName.Text.Trim(),
                Description=Description.Text.Trim(), Category=Category.SelectedItem as string, Maker=Maker.Text.Trim(),
                Supplier=Supplier.Text.Trim(),Unit=Unit.Text.Trim(),Stock=stock,Discount=discount,Kopecks=(long)(price*100)};
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            App.TryAction(this, delegate {
                store.Save(ReadForm(),replacement,remove);
                DialogResult = true;
            });
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (App.Confirm(this,"Удалить товар «" + ProductName.Text + "»?"))
                App.TryAction(this, delegate {
                    store.DeleteProduct(id);
                    DialogResult = true;
                });
        }
    }
}