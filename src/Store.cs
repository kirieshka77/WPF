using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Stroy
{
    internal sealed class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Maker { get; set; }
        public string Supplier { get; set; }
        public string Unit { get; set; }
        public long Kopecks { get; set; }
        public int Discount { get; set; }
        public int Stock { get; set; }
        public string Photo { get; set; }
        public string Price { get { return (Kopecks / 100m).ToString("N2") + " ₽"; } }
        public string Total { get { return Math.Round(Kopecks * (100m - Discount) / 10000m, 2, MidpointRounding.AwayFromZero).ToString("N2") + " ₽"; } }
        public bool Sale { get { return Discount > 12; } }
        public bool Empty { get { return Stock == 0; } }
        public bool Reduced { get { return Discount > 0; } }
        public string Title { get { return Sku + "   ·   " + Name; } }
        public string SearchText { get { return String.Join(" ", Sku, Name, Category, Description, Maker, Supplier, Unit, Photo); } }
        public BitmapSource Image { get { return Pictures.Read(Photo); } }
    }

    internal static class Pictures
    {
        internal static string Root = AppDomain.CurrentDomain.BaseDirectory;

        internal static BitmapSource Read(string relative)
        {
            try
            {
                if (!String.IsNullOrEmpty(relative))
                    return Load(Path.Combine(Root, relative));
            }
            catch (Exception)
            {
                // Отсутствующее или повреждённое фото не должно прерывать показ каталога.
            }
            return new BitmapImage(new Uri("pack://application:,,,/Stroy;component/Assets/picture.png"));
        }

        internal static BitmapSource Load(string file)
        {
            using (var stream = File.OpenRead(file))
            {
                var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.OnLoad);
                var frame = decoder.Frames[0];
                double ratio = Math.Min(1, Math.Min(300.0 / frame.PixelWidth, 200.0 / frame.PixelHeight));
                BitmapSource result = frame;
                if (ratio < 1)
                    result = new TransformedBitmap(frame, new System.Windows.Media.ScaleTransform(ratio, ratio));
                result.Freeze();
                return result;
            }
        }

        internal static string Write(BitmapSource image)
        {
            string relative = "Photos/" + Guid.NewGuid().ToString("N") + ".png";
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            using (var output = File.Create(Path.Combine(Root, relative)))
                encoder.Save(output);
            return relative;
        }
    }

    internal sealed class Order
    {
        public int Id { get; set; }
        public string Client { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public DateTime? Placed { get; set; }
        public DateTime Delivery { get; set; }
        public string DateText { get { return Placed.HasValue ? Placed.Value.ToString("dd.MM.yyyy") : "требует уточнения"; } }
        public string DeliveryText { get { return Delivery.ToString("dd.MM.yyyy"); } }
        public Dictionary<int,int> Lines = new Dictionary<int,int>();
        public string Articles { get; set; }
    }

    internal sealed class Store : IDisposable
    {
        private readonly Database db;
        public string FullName { get; private set; }
        public string Role { get; private set; }
        public bool Admin { get { return Role == "Администратор"; } }
        public bool Staff { get { return Admin || Role == "Менеджер"; } }

        public Store()
        {
            string root = Pictures.Root;
            string path = Path.Combine(root, "store.db");
            Directory.CreateDirectory(Path.Combine(root, "Photos"));
            if (!File.Exists(path))
            {
                // Копируем только при первом запуске. Пересборка не меняет рабочую базу.
                foreach (var file in Directory.GetFiles(Path.Combine(root, "Seed", "Photos")))
                    File.Copy(file, Path.Combine(root, "Photos", Path.GetFileName(file)), true);
                File.Copy(Path.Combine(root, "Seed", "store.db"), path);
            }
            db = new Database(path);
            Logout();
        }

        public bool Login(string login, string password)
        {
            Logout();
            var row = db.Query(@"SELECT u.full_name,r.name,u.salt,u.password_hash FROM users u
                JOIN roles r ON r.id=u.role_id WHERE u.login=?", login.Trim()).FirstOrDefault();
            if (row == null)
                return false;
            using (var pbkdf = new Rfc2898DeriveBytes(password, Convert.FromBase64String(row[2]), 100000, HashAlgorithmName.SHA256))
            {
                if (Convert.ToBase64String(pbkdf.GetBytes(32)) != row[3])
                    return false;
            }
            FullName = row[0];
            Role = row[1];
            return true;
        }

        public void Logout()
        {
            Role = "Гость";
            FullName = "Гость";
        }

        private void Require(bool allowed)
        {
            if (!allowed)
                throw new UnauthorizedAccessException("Недостаточно прав. Войдите под учётной записью с нужной ролью.");
        }

        public List<Product> Products()
        {
            return db.Query(@"SELECT p.id,p.sku,p.name,p.description,c.name,m.name,s.name,u.name,
                p.price_kop,p.stock,p.discount,p.photo FROM products p
                JOIN categories c ON c.id=p.category_id JOIN makers m ON m.id=p.maker_id
                JOIN suppliers s ON s.id=p.supplier_id JOIN units u ON u.id=p.unit_id ORDER BY p.id")
                .Select(r => new Product {
                    Id=int.Parse(r[0]), Sku=r[1], Name=r[2], Description=r[3], Category=r[4],
                    Maker=r[5], Supplier=r[6], Unit=r[7], Kopecks=long.Parse(r[8]),
                    Stock=int.Parse(r[9]), Discount=int.Parse(r[10]), Photo=r[11]
                }).ToList();
        }

        public IEnumerable<Product> Filter(List<Product> products, string query, string maker, int sort)
        {
            if (!Staff)
                return products;
            var terms = query.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            var result = products.Where(p => (maker == null || p.Maker == maker) &&
                terms.All(t => p.SearchText.IndexOf(t, StringComparison.CurrentCultureIgnoreCase) >= 0));
            switch (sort)
            {
                case 1: return result.OrderBy(p => p.Stock);
                case 2: return result.OrderByDescending(p => p.Stock);
                case 3: return result.OrderBy(p => p.Kopecks);
                case 4: return result.OrderByDescending(p => p.Kopecks);
                case 5: return result.OrderBy(p => p.Discount);
                case 6: return result.OrderByDescending(p => p.Discount);
                default: return result;
            }
        }

        public List<string> Options(string list)
        {
            Require(Admin);
            string sql;
            switch (list)
            {
                case "clients": sql = "SELECT full_name FROM users WHERE role_id=(SELECT id FROM roles WHERE name='Клиент')"; break;
                case "points": sql = "SELECT address FROM pickup_points"; break;
                case "categories": case "units": case "suppliers": case "makers": case "statuses":
                    sql = "SELECT name FROM " + list;
                    break;
                default: throw new ArgumentException("Неизвестный справочник");
            }
            return db.Query(sql).Select(x => x[0]).OrderBy(x => x).ToList();
        }

        private string Key(string table, string name)
        {
            // Имена таблиц заданы в коде. Значения из редактора всегда передаются параметрами.
            db.Query("INSERT OR IGNORE INTO " + table + "(name) VALUES (?)", name);
            return db.Scalar("SELECT id FROM " + table + " WHERE name=?", name);
        }

        private void Cleanup(string photo)
        {
            if (photo == null || !photo.StartsWith("Photos/") || photo != "Photos/" + Path.GetFileName(photo))
                return;
            if (db.Scalar("SELECT id FROM products WHERE photo=?", photo) == null)
                File.Delete(Path.Combine(Pictures.Root, photo));
        }

        public void Save(Product p, BitmapSource replacement, bool remove)
        {
            Require(Admin);
            if (new[] {p.Sku,p.Name,p.Description,p.Category,p.Maker,p.Supplier,p.Unit}.Any(String.IsNullOrWhiteSpace))
                throw new ArgumentException("Заполните все поля товара. Фотография необязательна.");
            if (p.Stock < 0 || p.Kopecks < 0 || p.Discount < 0 || p.Discount > 100)
                throw new ArgumentException("Укажите неотрицательные цену и остаток, скидку от 0 до 100 %.");
            if (db.Scalar("SELECT id FROM products WHERE sku=? AND id<>?",p.Sku,p.Id) != null)
                throw new ArgumentException("Артикул уже используется. Введите другой артикул.");
            string old = db.Scalar("SELECT photo FROM products WHERE id=?",p.Id);
            string photo = replacement != null ? Pictures.Write(replacement) : remove ? null : old;
            try
            {
                db.Transaction(delegate {
                    var args = new object[] {p.Sku,p.Name,p.Description,Key("categories",p.Category),
                        Key("makers",p.Maker),Key("suppliers",p.Supplier),Key("units",p.Unit),p.Kopecks,p.Stock,p.Discount,photo,
                        p.Id == 0 ? (object)null : p.Id};
                    if (p.Id == 0)
                        db.Query(@"INSERT INTO products(sku,name,description,category_id,maker_id,supplier_id,unit_id,
                            price_kop,stock,discount,photo,id) VALUES (?,?,?,?,?,?,?,?,?,?,?,?)",args);
                    else
                        db.Query(@"UPDATE products SET sku=?,name=?,description=?,category_id=?,maker_id=?,supplier_id=?,
                            unit_id=?,price_kop=?,stock=?,discount=?,photo=? WHERE id=?",args);
                });
            }
            catch
            {
                if (replacement != null)
                    Cleanup(photo);
                throw;
            }
            if (old != photo)
                Cleanup(old);
        }

        public void DeleteProduct(int id)
        {
            Require(Admin);
            if (db.Scalar("SELECT order_id FROM order_items WHERE product_id=?",id) != null)
                throw new InvalidOperationException("Товар входит в заказ. Удаление запрещено. Проверьте состав заказов.");
            string photo = db.Scalar("SELECT photo FROM products WHERE id=?",id);
            db.Query("DELETE FROM products WHERE id=?",id);
            Cleanup(photo);
        }

        public List<Order> Orders()
        {
            Require(Staff);
            var orders = new List<Order>();
            foreach (var row in db.Query(@"SELECT o.id,u.full_name,o.pickup_code,a.address,s.name,o.placed,o.delivery
                    FROM orders o JOIN users u ON u.id=o.client_id JOIN pickup_points a ON a.id=o.point_id
                    JOIN statuses s ON s.id=o.status_id ORDER BY o.id"))
            {
                var order = new Order {Id=int.Parse(row[0]),Client=row[1],Code=row[2],Address=row[3],Status=row[4],
                    Placed=row[5]==null ? (DateTime?)null : DateTime.Parse(row[5]),Delivery=DateTime.Parse(row[6])};
                var lines = db.Query(@"SELECT product_id,qty,sku FROM order_items JOIN products ON products.id=product_id
                    WHERE order_id=? ORDER BY order_items.rowid",order.Id);
                order.Articles = String.Join("    ·    ",lines.Select(r => r[2]+" × "+r[1]));
                foreach (var line in lines)
                    order.Lines.Add(int.Parse(line[0]),int.Parse(line[1]));
                orders.Add(order);
            }
            return orders;
        }

        public void SaveOrder(Order order)
        {
            Require(Admin);
            if (order.Client == null || order.Address == null || order.Status == null || String.IsNullOrWhiteSpace(order.Code))
                throw new ArgumentException("Выберите клиента, адрес, статус и заполните код получения.");
            if (!order.Placed.HasValue || order.Delivery.Date < order.Placed.Value.Date)
                throw new ArgumentException("Укажите обе даты. Дата выдачи не может быть раньше даты заказа.");
            if (order.Lines.Count == 0 || order.Lines.Values.Any(n => n <= 0))
                throw new ArgumentException("Добавьте хотя бы один товар. Количество должно быть целым и больше нуля.");
            db.Transaction(delegate {
                string client = db.Scalar(@"SELECT id FROM users WHERE full_name=? AND role_id=
                    (SELECT id FROM roles WHERE name='Клиент')",order.Client);
                var args = new object[] {client,db.Scalar("SELECT id FROM pickup_points WHERE address=?",order.Address),
                    db.Scalar("SELECT id FROM statuses WHERE name=?",order.Status),order.Placed.Value.ToString("yyyy-MM-dd"),
                    order.Delivery.ToString("yyyy-MM-dd"),order.Code, order.Id==0 ? (object)null : order.Id};
                int id = order.Id;
                if (id == 0)
                {
                    db.Query("INSERT INTO orders(client_id,point_id,status_id,placed,delivery,pickup_code,id) VALUES (?,?,?,?,?,?,?)",args);
                    id = int.Parse(db.Scalar("SELECT last_insert_rowid()"));
                }
                else
                {
                    db.Query("UPDATE orders SET client_id=?,point_id=?,status_id=?,placed=?,delivery=?,pickup_code=? WHERE id=?",args);
                    db.Query("DELETE FROM order_items WHERE order_id=?",id);
                }
                foreach (var line in order.Lines)
                    db.Query("INSERT INTO order_items VALUES (?,?,?)",id,line.Key,line.Value);
            });
        }

        public void DeleteOrder(int id)
        {
            Require(Admin);
            db.Query("DELETE FROM orders WHERE id=?",id);
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}