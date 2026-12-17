PRAGMA foreign_keys = ON;
CREATE TABLE roles (
  id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE
);
CREATE TABLE users (
  id INTEGER PRIMARY KEY, role_id INTEGER NOT NULL REFERENCES roles(id),
  full_name TEXT NOT NULL, login TEXT NOT NULL UNIQUE COLLATE NOCASE,
  salt TEXT NOT NULL, password_hash TEXT NOT NULL
);
CREATE TABLE categories (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE);
CREATE TABLE suppliers (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE);
CREATE TABLE makers (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE);
CREATE TABLE units (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE);
CREATE TABLE products (
  id INTEGER PRIMARY KEY, sku TEXT NOT NULL UNIQUE COLLATE NOCASE,
  name TEXT NOT NULL, description TEXT NOT NULL,
  category_id INTEGER NOT NULL REFERENCES categories(id),
  maker_id INTEGER NOT NULL REFERENCES makers(id),
  supplier_id INTEGER NOT NULL REFERENCES suppliers(id),
  unit_id INTEGER NOT NULL REFERENCES units(id),
  price_kop INTEGER NOT NULL CHECK(price_kop >= 0 AND typeof(price_kop)='integer'),
  stock INTEGER NOT NULL CHECK(stock >= 0 AND typeof(stock)='integer'),
  discount INTEGER NOT NULL CHECK(discount BETWEEN 0 AND 100 AND typeof(discount)='integer'),
  photo TEXT
);
CREATE TABLE pickup_points (id INTEGER PRIMARY KEY, address TEXT NOT NULL UNIQUE);
CREATE TABLE statuses (id INTEGER PRIMARY KEY, name TEXT NOT NULL UNIQUE);
CREATE TABLE orders (
  id INTEGER PRIMARY KEY, client_id INTEGER NOT NULL REFERENCES users(id),
  point_id INTEGER NOT NULL REFERENCES pickup_points(id),
  status_id INTEGER NOT NULL REFERENCES statuses(id),
  placed TEXT, delivery TEXT NOT NULL, pickup_code TEXT NOT NULL,
  CHECK(placed IS NULL OR placed <= delivery)
);
CREATE TABLE order_items (
  order_id INTEGER NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
  product_id INTEGER NOT NULL REFERENCES products(id) ON DELETE RESTRICT,
  qty INTEGER NOT NULL CHECK(qty > 0 AND typeof(qty)='integer'),
  PRIMARY KEY(order_id, product_id)
);
CREATE INDEX by_product ON order_items(product_id);
