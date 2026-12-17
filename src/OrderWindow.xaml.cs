using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Stroy
{
    public partial class OrderWindow : Window
    {
        private readonly Store store;
        private readonly int id;
        private readonly List<Product> products;

        internal OrderWindow(Store data, Order order)
        {
            InitializeComponent();
            MaxHeight = Math.Max(480,SystemParameters.WorkArea.Height);
            store = data;
            User.Text = data.FullName;
            products = data.Products();
            Client.ItemsSource = data.Options("clients");
            Address.ItemsSource = data.Options("points");
            Status.ItemsSource = data.Options("statuses");
            Placed.DateValidationError += BadDate;
            Delivery.DateValidationError += BadDate;
            if (order == null)
            {
                Title = Header.Text = "Добавление заказа";
                DeleteButton.Visibility = Visibility.Collapsed;
                order = new Order {Status="Новый",Placed=DateTime.Today,Delivery=DateTime.Today.AddDays(1)};
                InsertLine(0,1);
            }
            else
            {
                id = order.Id;
                Title = Header.Text = "Редактирование заказа № " + id;
                foreach (var pair in order.Lines)
                    InsertLine(pair.Key,pair.Value);
            }
            Client.SelectedItem = order.Client;
            Status.SelectedItem = order.Status;
            Address.SelectedItem = order.Address;
            Code.Text = order.Code;
            Placed.SelectedDate = order.Placed;
            Delivery.SelectedDate = order.Delivery;
            if (!order.Placed.HasValue)
                DateNote.Text = "В исходном файле указано 30.02.2025. Уточните дату заказа перед сохранением.";
        }

        private void BadDate(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            e.ThrowException = false;
            ((DatePicker)sender).SelectedDate = null;
            DateNote.Text = "Проверьте дату или выберите её в календаре.";
        }

        private void AddLine(object sender, RoutedEventArgs e)
        {
            InsertLine(0,1);
        }

        private void InsertLine(int selected, int qty)
        {
            var line = new DockPanel {Margin=new Thickness(0,0,0,8)};
            var remove = new Button {Content="Убрать",Width=96,Margin=new Thickness(12,0,0,0)};
            remove.Click += delegate { Lines.Children.Remove(line); };
            var quantity = new TextBox {Text=qty.ToString(),Width=100,Margin=new Thickness(12,0,0,0)};
            var product = new ComboBox {ItemsSource=products,DisplayMemberPath="Title",SelectedValuePath="Id",SelectedValue=selected};
            DockPanel.SetDock(remove,Dock.Right);
            DockPanel.SetDock(quantity,Dock.Right);
            line.Children.Add(remove);
            line.Children.Add(quantity);
            line.Children.Add(product);
            Lines.Children.Add(line);
        }

        internal Order ReadForm()
        {
            if (!Placed.SelectedDate.HasValue || !Delivery.SelectedDate.HasValue)
                throw new ArgumentException("Укажите даты заказа и выдачи в календаре.");
            var order = new Order {Id=id, Client=Client.SelectedItem as string, Status=Status.SelectedItem as string,
                Address=Address.SelectedItem as string, Code=Code.Text.Trim(), Placed=Placed.SelectedDate, Delivery=Delivery.SelectedDate.Value};
            foreach (DockPanel line in Lines.Children)
            {
                var item = ((ComboBox)line.Children[2]).SelectedItem as Product;
                int qty;
                if (item == null || !int.TryParse(((TextBox)line.Children[1]).Text,out qty) || qty <= 0)
                    throw new ArgumentException("Выберите товар и укажите целое количество больше нуля для каждой строки.");
                if (order.Lines.ContainsKey(item.Id))
                    throw new ArgumentException("Артикул " + item.Sku + " повторяется. Объедините количества в одной строке.");
                order.Lines.Add(item.Id,qty);
            }
            return order;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            App.TryAction(this, delegate {
                store.SaveOrder(ReadForm());
                DialogResult = true;
            });
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (App.Confirm(this,"Удалить заказ № " + id + " вместе с его позициями?"))
                App.TryAction(this, delegate {
                    store.DeleteOrder(id);
                    DialogResult = true;
                });
        }
    }
}