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

BEGIN TRANSACTION;
INSERT INTO roles VALUES (1,'Администратор');
INSERT INTO roles VALUES (2,'Менеджер');
INSERT INTO roles VALUES (3,'Клиент');
INSERT INTO users VALUES (1,1,'Ворсин Петр Евгеньевич','94d5ous@gmail.com','TYAxnIrW0T04mMYG/3rEww==','AZTnIGT3sz0nvRtFwn3BNesdFS6zTsaDssQzs7Bh2xU=');
INSERT INTO users VALUES (2,1,'Старикова Елена Павловна','uth4iz@mail.com','0HxONaxaQZQO0o3Zyhv7Sw==','Sz3CJfxvXJuq4GReE7GXxKR9FGSNGLCZMUL17w9m6rk=');
INSERT INTO users VALUES (3,1,'Одинцов Серафим Артёмович','yzls62@outlook.com','hahZbk3hpIg5pXSpj/w+LQ==','NsK+ChRBGPisQx3qtQUy7GrFHNhCwSc6gkxYejptUkg=');
INSERT INTO users VALUES (4,2,'Степанов Михаил Артёмович','1diph5e@tutanota.com','dSaKuAFK3iySMER//yqLfQ==','Ig7f7iHg9ps9d5T3RrSLHrAoeHiIqjMB6A/hOAugkZM=');
INSERT INTO users VALUES (5,2,'Ворсин Петр Евгеньевич','tjde7c@yahoo.com','aSAdhk+69/5ZUOiyBp9Ltg==','57TvB6HFBfUbwwrA9ZvJ3K7AcPcjp/cq9BINwRC0iw4=');
INSERT INTO users VALUES (6,2,'Старикова Елена Павловна','wpmrc3do@tutanota.com','SlCgdPBcsHjoYu7aXlz4vA==','hWscyq2S7VbvPWc3knyiqIHUOZAupTjtGQf168i0VVI=');
INSERT INTO users VALUES (7,3,'Михайлюк Анна Вячеславовна','5d4zbu@tutanota.com','UAeMnv6ZEPWc+cd3FY3GRg==','YflNjHUsZtg70vGWayMg+Z8TqRXHyqLuJ767fDxhp1s=');
INSERT INTO users VALUES (8,3,'Ситдикова Елена Анатольевна','ptec8ym@yahoo.com','MUG05iRQY4590c+jozBdMA==','9HWjXOguLxpX5c/gOpnEJIp+x1n70qZzi7emEYyvT7w=');
INSERT INTO users VALUES (9,3,'Никифорова Весения Николаевна','1qz4kw@mail.com','qqnsDI1MCsbSO2LNwTO2gQ==','DgV/sFq3rpKxoIxDZi47NmMm6+BejMY4bOBjQTKIv5s=');
INSERT INTO users VALUES (10,3,'Сазонов Руслан Германович','4np6se@mail.com','I3x21NeeydljwaMtqC0ESQ==','QuEWmlAbFiH8UrQmFLFBXJcm37LjqQr71m78iVG8Ex8=');
INSERT INTO categories VALUES (1,'Общестроительные материалы');
INSERT INTO categories VALUES (2,'Стеновые и фасадные материалы');
INSERT INTO categories VALUES (3,'Сухие строительные смеси и гидроизоляция');
INSERT INTO categories VALUES (4,'Ручной инструмент');
INSERT INTO categories VALUES (5,'Защита лица, глаз, головы');
INSERT INTO makers VALUES (1,'М500');
INSERT INTO makers VALUES (2,'Изостронг');
INSERT INTO makers VALUES (3,'Knauf');
INSERT INTO makers VALUES (4,'MixMaster');
INSERT INTO makers VALUES (5,'ЛСР');
INSERT INTO makers VALUES (6,'ВОЛМА');
INSERT INTO makers VALUES (7,'Vinylon');
INSERT INTO makers VALUES (8,'Павловский завод');
INSERT INTO makers VALUES (9,'Weber');
INSERT INTO makers VALUES (10,'Hesler');
INSERT INTO makers VALUES (11,'Armero');
INSERT INTO makers VALUES (12,'Wenzo Roma');
INSERT INTO makers VALUES (13,'KILIMGRIN');
INSERT INTO makers VALUES (14,'Исток');
INSERT INTO makers VALUES (15,'RUIZ');
INSERT INTO makers VALUES (16,'Husqvarna');
INSERT INTO makers VALUES (17,'Delta');
INSERT INTO suppliers VALUES (1,'М500');
INSERT INTO suppliers VALUES (2,'Изостронг');
INSERT INTO suppliers VALUES (3,'Knauf');
INSERT INTO suppliers VALUES (4,'MixMaster');
INSERT INTO suppliers VALUES (5,'ЛСР');
INSERT INTO suppliers VALUES (6,'ВОЛМА');
INSERT INTO suppliers VALUES (7,'Vinylon');
INSERT INTO suppliers VALUES (8,'Павловский завод');
INSERT INTO suppliers VALUES (9,'Weber');
INSERT INTO suppliers VALUES (10,'Hesler');
INSERT INTO suppliers VALUES (11,'Armero');
INSERT INTO suppliers VALUES (12,'Wenzo Roma');
INSERT INTO suppliers VALUES (13,'KILIMGRIN');
INSERT INTO suppliers VALUES (14,'Исток');
INSERT INTO suppliers VALUES (15,'RUIZ');
INSERT INTO suppliers VALUES (16,'Husqvarna');
INSERT INTO suppliers VALUES (17,'Delta');
INSERT INTO units VALUES (1,'шт.');
INSERT INTO products VALUES (1,'PMEZMH','Цемент','Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг',1,1,1,1,44000,34,8,'Photos/PMEZMH.jpg');
INSERT INTO products VALUES (2,'BPV4MM','Пленка техническая','Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м',1,2,2,1,800,2,8,'Photos/BPV4MM.jpg');
INSERT INTO products VALUES (3,'JVL42J','Пленка техническая','Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м',1,2,2,1,1300,34,4,'Photos/JVL42J.jpg');
INSERT INTO products VALUES (4,'F895RB','Песок строительный','Песок строительный 50 кг',1,3,3,1,10200,7,6,'Photos/F895RB.jpg');
INSERT INTO products VALUES (5,'3XBOTN','Керамзит фракция','Керамзит фракция 10-20 мм 0,05 куб.м',1,4,4,1,11000,21,5,'Photos/3XBOTN.jpeg');
INSERT INTO products VALUES (6,'3L7RCZ','Газобетон','Газобетон ЛСР 100х250х625 мм D400',2,5,5,1,740000,20,2,'Photos/3L7RCZ.jpg');
INSERT INTO products VALUES (7,'S72AM3','Пазогребневая плита','Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая',2,6,6,1,50000,35,5,'Photos/S72AM3.jpg');
INSERT INTO products VALUES (8,'2G3280','Угол наружный','Угол наружный Vinylon 3050 мм серо-голубой',2,7,7,1,79500,20,9,'Photos/2G3280.jpg');
INSERT INTO products VALUES (9,'MIO8YV','Кирпич','Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF',2,6,6,1,3000,31,9,'Photos/MIO8YV.jpg');
INSERT INTO products VALUES (10,'UER2QD','Скоба для пазогребневой плиты','Скоба для пазогребневой плиты Knauf С1 120х100 мм',2,3,3,1,2500,27,8,'Photos/UER2QD.jpg');
INSERT INTO products VALUES (11,'ZR70B4','Кирпич','Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF',2,8,8,1,1600,0,3,NULL);
INSERT INTO products VALUES (12,'LPDDM4','Штукатурка гипсовая','Штукатурка гипсовая Knauf Ротбанд 30 кг',3,3,3,1,50000,38,6,NULL);
INSERT INTO products VALUES (13,'LQ48MW','Штукатурка гипсовая','Штукатурка гипсовая Knauf МП-75 машинная 30 кг',3,9,9,1,46200,33,6,NULL);
INSERT INTO products VALUES (14,'O43COU','Шпаклевка','Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг',3,6,6,1,75000,16,1,NULL);
INSERT INTO products VALUES (15,'M26EXW','Клей для плитки, керамогранита и камня','Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг',3,3,3,1,34000,0,8,NULL);
INSERT INTO products VALUES (16,'K0YACK','Смесь цементно-песчаная','Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг',3,4,4,1,16000,19,8,NULL);
INSERT INTO products VALUES (17,'ASPXSG','Ровнитель','Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг',3,9,9,1,71100,20,10,NULL);
INSERT INTO products VALUES (18,'ZKQ5FF','Лезвие для ножа','Лезвие для ножа Hesler 18 мм прямое (10 шт.)',4,10,10,1,6500,6,6,NULL);
INSERT INTO products VALUES (19,'4WZEOT','Лезвие для ножа','Лезвие для ножа Armero 18 мм прямое (10 шт.)',4,11,11,1,11000,17,6,NULL);
INSERT INTO products VALUES (20,'4JR1HN','Шпатель','Шпатель малярный 100 мм с пластиковой ручкой',4,10,10,1,2600,7,6,NULL);
INSERT INTO products VALUES (21,'Z3XFSP','Нож строительный','Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус',4,10,10,1,6300,5,8,NULL);
INSERT INTO products VALUES (22,'I6MH89','Валик','Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой',4,12,12,1,32600,3,12,NULL);
INSERT INTO products VALUES (23,'83M5ME','Кисть','Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе',4,11,11,1,12200,26,9,NULL);
INSERT INTO products VALUES (24,'61PGH3','Очки защитные','Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами',5,13,13,1,18400,25,6,NULL);
INSERT INTO products VALUES (25,'GN6ICZ','Каска защитная','Каска защитная Исток (КАС001О) оранжевая',5,14,14,1,15400,8,15,NULL);
INSERT INTO products VALUES (26,'Z3LO0U','Очки защитные','Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами',5,15,15,1,22800,11,9,NULL);
INSERT INTO products VALUES (27,'QHNOKR','Маска защитная','Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая',5,14,14,1,25100,22,2,NULL);
INSERT INTO products VALUES (28,'EQ6RKO','Подшлемник','Подшлемник для каски одноразовый',5,16,16,1,3600,22,17,NULL);
INSERT INTO products VALUES (29,'81F1WG','Каска защитная','Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая',5,17,17,1,150000,13,2,NULL);
INSERT INTO products VALUES (30,'0YGHZ7','Очки защитные','Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами',5,16,16,1,70000,36,9,NULL);
INSERT INTO statuses VALUES (1,'Завершен');
INSERT INTO statuses VALUES (2,'Новый');
INSERT INTO pickup_points VALUES (1,'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO pickup_points VALUES (2,'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO pickup_points VALUES (3,'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO pickup_points VALUES (4,'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO pickup_points VALUES (5,'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO pickup_points VALUES (6,'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO pickup_points VALUES (7,'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO pickup_points VALUES (8,'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO pickup_points VALUES (9,'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO pickup_points VALUES (10,'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO pickup_points VALUES (11,'410172, г. Лесной, ул. Северная, 13');
INSERT INTO pickup_points VALUES (12,'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO pickup_points VALUES (13,'454311, г. Лесной, ул. Новая, 19');
INSERT INTO pickup_points VALUES (14,'660007, г. Лесной, ул. Октябрьская, 19');
INSERT INTO pickup_points VALUES (15,'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO pickup_points VALUES (16,'394060, г. Лесной, ул. Фрунзе, 43');
INSERT INTO pickup_points VALUES (17,'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO pickup_points VALUES (18,'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO pickup_points VALUES (19,'625683, г. Лесной, ул. 8 Марта');
INSERT INTO pickup_points VALUES (20,'450983, г. Лесной, ул. Комсомольская, 26');
INSERT INTO pickup_points VALUES (21,'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO pickup_points VALUES (22,'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO pickup_points VALUES (23,'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO pickup_points VALUES (24,'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO pickup_points VALUES (25,'614164, г. Лесной, ул. Степная, 30');
INSERT INTO pickup_points VALUES (26,'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO pickup_points VALUES (27,'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO pickup_points VALUES (28,'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO pickup_points VALUES (29,'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO pickup_points VALUES (30,'625283, г. Лесной, ул. Победы, 46');
INSERT INTO pickup_points VALUES (31,'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO pickup_points VALUES (32,'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO pickup_points VALUES (33,'450375, г. Лесной ул. Клубная, 44');
INSERT INTO pickup_points VALUES (34,'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO pickup_points VALUES (35,'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO pickup_points VALUES (36,'190949, г. Лесной, ул. Мичурина, 26');
INSERT INTO orders VALUES (1,7,1,1,'2025-02-27','2025-04-20','901');
INSERT INTO orders VALUES (2,8,11,1,'2024-09-28','2025-04-21','902');
INSERT INTO orders VALUES (3,9,2,1,'2025-03-21','2025-04-22','903');
INSERT INTO orders VALUES (4,10,11,1,'2025-02-20','2025-04-23','904');
INSERT INTO orders VALUES (5,7,2,1,'2025-03-17','2025-04-24','905');
INSERT INTO orders VALUES (6,8,15,1,'2025-03-01','2025-04-25','906');
INSERT INTO orders VALUES (7,9,3,1,NULL,'2025-04-26','907');
INSERT INTO orders VALUES (8,10,19,2,'2025-03-31','2025-04-27','908');
INSERT INTO orders VALUES (9,9,5,2,'2025-04-02','2025-04-28','909');
INSERT INTO orders VALUES (10,10,19,2,'2025-04-03','2025-04-29','910');
INSERT INTO order_items VALUES (1,1,2);
INSERT INTO order_items VALUES (1,2,2);
INSERT INTO order_items VALUES (2,3,1);
INSERT INTO order_items VALUES (2,4,1);
INSERT INTO order_items VALUES (3,5,10);
INSERT INTO order_items VALUES (3,6,10);
INSERT INTO order_items VALUES (4,7,5);
INSERT INTO order_items VALUES (4,8,4);
INSERT INTO order_items VALUES (5,9,2);
INSERT INTO order_items VALUES (5,10,2);
INSERT INTO order_items VALUES (6,11,1);
INSERT INTO order_items VALUES (6,12,1);
INSERT INTO order_items VALUES (7,13,10);
INSERT INTO order_items VALUES (7,14,10);
INSERT INTO order_items VALUES (8,15,5);
INSERT INTO order_items VALUES (8,16,4);
INSERT INTO order_items VALUES (9,17,5);
INSERT INTO order_items VALUES (9,18,1);
INSERT INTO order_items VALUES (10,19,5);
INSERT INTO order_items VALUES (10,20,5);
COMMIT;
