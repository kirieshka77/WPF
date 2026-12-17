using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Stroy
{
    public partial class MainWindow : Window
    {
        internal readonly Store Data = new Store();
        private List<Product> products;
        private bool orders;
        private bool loading;

        public MainWindow()
        {
            InitializeComponent();
            MaxHeight = SystemParameters.WorkArea.Height;
            if (MaxHeight < 560)
                MaxHeight = double.PositiveInfinity;
            Login.Focus();
            Closed += delegate { Data.Dispose(); };
        }

        internal void SignIn(object sender, RoutedEventArgs e)
        {
            if (Data.Login(Login.Text, Password.Password))
                BeginSession();
            else
            {
                Failure.Text = "Не удалось войти. Проверьте логин и пароль.";
                Password.Clear();
                Password.Focus();
            }
        }

        internal void Guest(object sender, RoutedEventArgs e)
        {
            Data.Logout();
            BeginSession();
        }

        private void BeginSession()
        {
            Password.Clear();
            Failure.Text = "";
            Person.Text = Data.FullName;
            Role.Text = Data.Staff || Data.Role == "Клиент" ? Data.Role : "";
            LoginPanel.Visibility = Visibility.Collapsed;
            Workspace.Visibility = Visibility.Visible;
            orders = false;
            Sort.SelectedIndex = 0;
            RefreshData();
        }

        internal void Exit(object sender, RoutedEventArgs e)
        {
            Data.Logout();
            Workspace.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            Title = "Вход • СтройМатериалы";
            products = null;
            Rows.ItemsSource = null;
            Login.Clear();
            Search.Clear();
            Maker.ItemsSource = null;
            Login.Focus();
        }

        internal void ShowOrders(object sender, RoutedEventArgs e)
        {
            if (!Data.Staff)
                return;
            orders = true;
            RefreshData();
        }

        internal void Back(object sender, RoutedEventArgs e)
        {
            orders = false;
            RefreshData();
        }

        private void Reset(object sender, RoutedEventArgs e)
        {
            Search.Clear();
            Sort.SelectedIndex = 0;
            Maker.SelectedIndex = 0;
        }

        private void RefreshData()
        {
            Heading.Text = orders ? "Заказы" : "Каталог товаров";
            Title = Heading.Text + " • СтройМатериалы";
            Add.Content = orders ? "Добавить заказ" : "Добавить товар";
            Add.Visibility = Data.Admin ? Visibility.Visible : Visibility.Collapsed;
            Filters.Visibility = ToOrders.Visibility = !orders && Data.Staff ? Visibility.Visible : Visibility.Collapsed;
            GoBack.Visibility = orders ? Visibility.Visible : Visibility.Collapsed;
            Rows.ItemTemplate = (DataTemplate)Rows.Resources[orders ? "Orders" : "Goods"];
            Rows.Cursor = Data.Admin ? Cursors.Hand : Cursors.Arrow;
            Hint.Text = Data.Admin ? "Нажмите на карточку, чтобы изменить или удалить запись." : "Режим просмотра";
            if (!orders)
            {
                loading = true;
                string selected = Maker.SelectedItem as string;
                products = Data.Products();
                var makers = products.Select(p => p.Maker).Distinct().OrderBy(x => x).ToList();
                makers.Insert(0,"Все производители");
                Maker.ItemsSource = makers;
                Maker.SelectedIndex = Math.Max(0, makers.IndexOf(selected));
                loading = false;
                Changed(null,null);
            }
            else
            {
                var list = Data.Orders();
                Rows.ItemsSource = list;
                Count.Text = list.Count.ToString();
                Nothing.Text = list.Count == 0 ? "Заказов пока нет" : "";
                Scroll.ScrollToTop();
            }
        }

        private void Changed(object sender, RoutedEventArgs e)
        {
            if (loading || products == null || orders)
                return;
            var list = Data.Filter(products,Search.Text,Maker.SelectedIndex > 0 ? (string)Maker.SelectedItem : null,Sort.SelectedIndex).ToList();
            Count.Text = Data.Staff ? list.Count + " из " + products.Count : products.Count.ToString();
            Nothing.Text = list.Count > 0 ? "" : Data.Staff ? "Товары не найдены. Измените условия поиска." : "Нет товаров";
            Rows.ItemsSource = list;
            Scroll.ScrollToTop();
        }

        private void Create(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        private void Edit(object sender, MouseButtonEventArgs e)
        {
            OpenEditor(((FrameworkElement)sender).DataContext);
        }

        private void OpenEditor(object item)
        {
            if (!Data.Admin)
                return;
            Window editor = orders ? (Window)new OrderWindow(Data,item as Order) : new ProductWindow(Data,item as Product);
            editor.Owner = this;
            if (editor.ShowDialog() == true)
                RefreshData();
        }
    }
}