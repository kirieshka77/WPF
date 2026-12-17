using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Stroy;

class Checks
{
    static int count;

    static void Check(bool value, string message)
    {
        if (!value)
            throw new Exception(message);
        Console.WriteLine("OK " + (++count) + " " + message);
    }

    static void Reject<T>(Action action, string message) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true,message);
            return;
        }
        throw new Exception(message);
    }

    static void Screen(Window window, string name, int width, int height)
    {
        var root = (FrameworkElement)window.Content;
        root.Measure(new Size(width,height));
        root.Arrange(new Rect(0,0,width,height));
        root.UpdateLayout();
        var bitmap = new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        bitmap.Render(root);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create("screens/" + name + ".png"))
            encoder.Save(stream);
    }

    static void SignIn(MainWindow window, string login, string password)
    {
        window.Login.Text = login;
        window.Password.Password = password;
        window.SignIn(null,null);
    }

    [STAThread]
    static int Main()
    {
        try
        {
            Directory.CreateDirectory("screens");
            var app = new App();
            app.InitializeComponent();
            var window = new MainWindow();
            window.WindowStartupLocation=WindowStartupLocation.Manual;
            window.Left=-12000;
            window.Top=-12000;
            window.ShowInTaskbar=false;
            window.ShowActivated=false;
            window.Show();
            Check(window.IsVisible && window.LoginPanel.IsVisible,"login window shown");
            var data = window.Data;
            Screen(window,"login",940,550);
            SignIn(window,"94d5ous@gmail.com","wrong");
            Check(window.Failure.Text.Length>0 && !data.Staff,"invalid password");
            window.Guest(null,null);
            Check(window.Rows.Items.Count==30 && window.Filters.Visibility==Visibility.Collapsed,"guest catalog");
            Reject<UnauthorizedAccessException>(()=>data.Orders(),"guest cannot access orders");
            Screen(window,"guest",1030,660);
            window.Exit(null,null);
            SignIn(window,"5d4zbu@tutanota.com","rwVDh9");
            Check(data.Role=="Клиент" && window.Person.Text.StartsWith("Михайлюк"),"client name");
            Reject<UnauthorizedAccessException>(()=>data.DeleteProduct(25),"client cannot write");
            Check(window.Filters.Visibility==Visibility.Collapsed && window.Rows.Items.Count==30,"client catalog");
            Screen(window,"client",1030,660);
            window.Exit(null,null);
            SignIn(window,"1diph5e@tutanota.com","8ntwUp");
            Check(data.Role=="Менеджер" && window.Add.Visibility==Visibility.Collapsed,"manager controls");
            window.Search.Text = "пленка 100";
            window.Sort.SelectedIndex = 4;
            window.Maker.SelectedItem = "Изостронг";
            Check(window.Rows.Items.Count==1 && ((Product)window.Rows.Items[0]).Sku=="JVL42J","combined search");
            window.Search.Text = "пленка";
            Check(window.Rows.Items.Count==2 && ((Product)window.Rows.Items[0]).Kopecks==1300,"sort preserved");
            Screen(window,"manager",1090,610);
            window.ShowOrders(null,null);
            Check(window.Rows.Items.Count==10 && data.Orders().Sum(o=>o.Lines.Count)==20,"orders and items");
            Reject<UnauthorizedAccessException>(()=>data.DeleteOrder(1),"manager cannot delete orders");
            window.Back(null,null);
            Check(window.Rows.Items.Count==2 && window.Sort.SelectedIndex==4,"back to search");
            window.Exit(null,null);
            SignIn(window,"94d5ous@gmail.com","uzWC67");
            Check(data.Admin && window.Rows.Items.Count==30 && window.Add.Visibility==Visibility.Visible,"admin controls");
            Screen(window,"catalog",1090,776);
            window.Sort.SelectedIndex = 6;
            Screen(window,"sale",1090,776);
            window.Sort.SelectedIndex = 1;
            Screen(window,"empty",1090,776);
            var products = data.Products();
            Check(products[0].Total.Contains("404,80") && !products[21].Sale && products[24].Sale,"prices and threshold");
            Check(products[4].Image.PixelHeight==182 && products[11].Image.PixelHeight==300,"photo and fallback");
            foreach (int sort in Enumerable.Range(1,6))
            {
                var values = data.Filter(products,"",null,sort).Select(p => sort<=2?p.Stock:sort<=4?p.Kopecks:p.Discount);
                Check(values.SequenceEqual(sort%2==1 ? values.OrderBy(x=>x) : values.OrderByDescending(x=>x)),"sort "+sort);
            }
            window.ShowOrders(null,null);
            Screen(window,"orders",1060,670);
            var pw = new ProductWindow(data,products.First());
            Screen(pw,"product",790,602);
            Check(pw.ReadForm().Kopecks==44000 && pw.ReadForm().Maker=="М500","prefill product");
            pw.Price.Text="-1";
            Reject<ArgumentException>(()=>pw.ReadForm(),"negative price");
            pw.Price.Text="10.999";
            Reject<ArgumentException>(()=>pw.ReadForm(),"fraction of kopeck");
            pw.Price.Text="10,99";
            pw.Stock.Text="-1";
            Reject<ArgumentException>(()=>pw.ReadForm(),"negative stock");
            pw.Stock.Text="5";
            Reject<InvalidOperationException>(()=>data.DeleteProduct(1),"linked item protected");
            var copy = pw.ReadForm();
            copy.Id=0;
            copy.Sku="TEST";
            var picture = Pictures.Load("Seed/Photos/PMEZMH.jpg");
            var large = new TransformedBitmap(picture,new ScaleTransform(4,4));
            var temp = Pictures.Write(large);
            var scaled = Pictures.Load(temp);
            Check(scaled.PixelWidth<=300 && scaled.PixelHeight<=200,"image size limit");
            File.Delete(temp);
            data.Save(copy,picture,false);
            var added=data.Products().Last();
            Check(added.Id==31 && added.Kopecks==1099,"insert product");
            string oldFile=added.Photo;
            added.Name="Тест";
            data.Save(added,picture,false);
            Check(!File.Exists(oldFile) && data.Products().Last().Name=="Тест","replace photo and edit");
            var ow=new OrderWindow(data,data.Orders()[0]);
            Screen(ow,"order",790,580);
            var order=ow.ReadForm();
            Check(order.Lines.Count==2 && order.Client.StartsWith("Михайлюк"),"prefill order");
            order.Id=0;
            order.Lines.Add(added.Id,2);
            data.SaveOrder(order);
            order=data.Orders().Last();
            Check(order.Id==11 && order.Lines.Count==3,"create order");
            order.Status="Новый";
            order.Lines[added.Id]=4;
            data.SaveOrder(order);
            Check(data.Orders().Last().Lines[added.Id]==4 && data.Orders().Last().Status=="Новый","edit order");
            order.Lines.Add(9999,5);
            Reject<IOException>(()=>data.SaveOrder(order),"unknown product");
            Check(data.Orders().Last().Lines.Count==3,"transaction rollback");
            order.Delivery=new DateTime(2000,1,1);
            Reject<ArgumentException>(()=>data.SaveOrder(order),"invalid dates");
            data.DeleteOrder(11);
            data.DeleteProduct(31);
            Check(data.Products().Count==30 && data.Orders().Count==10,"delete order then product");
            window.Close();
            using (var db=new Database("store.db"))
                Check(db.Query("PRAGMA foreign_key_check").Count==0 && db.Scalar("PRAGMA integrity_check")=="ok","database integrity");
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error);
            return 1;
        }
    }
}
