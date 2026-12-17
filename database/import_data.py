"""python import_data.py <распакованная папка import> (требуется openpyxl)."""
from pathlib import Path
import base64, hashlib, os, shutil, sqlite3, sys
import openpyxl

source = Path(sys.argv[1])
root = Path(__file__).resolve().parent
data = root.parent / 'src' / 'Seed'
photos = data / 'Photos'
photos.mkdir(parents=True, exist_ok=True)
db = sqlite3.connect(':memory:')
db.executescript((root/'schema.sql').read_text(encoding='utf-8'))

def rows(name, skip=1):
    sheet = openpyxl.load_workbook(source/(name+'.xlsx'), data_only=True).active
    return [[v.strip() if isinstance(v,str) else v for v in r]
            for r in list(sheet.values)[skip:] if r[0] is not None]

def key(table, name):
    db.execute(f'INSERT OR IGNORE INTO {table}(name) VALUES (?)', (name,))
    return db.execute(f'SELECT id FROM {table} WHERE name=?', (name,)).fetchone()[0]

def encode(value):
    return base64.b64encode(value).decode()

clients = {}
for i,(role,person,login,password) in enumerate(rows('user_import'),1):
    role = role.replace('Авторизированный клиент','Клиент')
    salt = os.urandom(16)
    digest = hashlib.pbkdf2_hmac('sha256',password.encode(),salt,100000)
    db.execute('INSERT INTO users VALUES (?,?,?,?,?,?)',
               (i,key('roles',role),person,login,encode(salt),encode(digest)))
    if role == 'Клиент':
        clients[person] = i
for i,(address,) in enumerate(rows('Пункты выдачи_import',0),1):
    address = ' '.join(address.split()).replace('г.Лесной','г. Лесной')
    db.execute('INSERT INTO pickup_points VALUES (?,?)',(i,address))
products = {}
for i,(sku,name,unit,price,supplier,maker,category,discount,stock,desc,photo) in enumerate(rows('Tovar'),1):
    products[sku] = i
    if sku == '3XBOTN':
        photo = '3XBOTN.jpeg'
    if photo:
        assert Path(photo).name == photo
        shutil.copyfile(source/photo, photos/photo)
    db.execute('INSERT INTO products VALUES (?,?,?,?,?,?,?,?,?,?,?,?)',
               (i,sku,name,desc,key('categories',category),key('makers',maker),key('suppliers',supplier),
                key('units',unit),round(price*100),stock,discount,'Photos/'+photo if photo else None))
for row in rows('Заказ_import'):
    number,items,placed,delivery,point,person,code,status = row[:8]
    if number == 7 and placed == '30.02.2025':
        placed = None
        items = items.replace('O43COU8,','O43COU,')
    db.execute('INSERT INTO orders VALUES (?,?,?,?,?,?,?)',
               (number,clients[person],point,key('statuses',status),placed.date().isoformat() if placed else None,
                delivery.date().isoformat(),str(code)))
    parts = [v.strip() for v in items.split(',')]
    assert len(parts)%2 == 0
    for sku,qty in zip(parts[::2],parts[1::2]):
        db.execute('INSERT INTO order_items VALUES (?,?,?)',(number,products[sku],int(qty)))
db.commit()
assert not db.execute('PRAGMA foreign_key_check').fetchall()
dest = data/'store.db'
with sqlite3.connect(dest) as target:
    db.backup(target)
# Схема создается до загрузки записей, родительские записи идут первыми.
lines = (root/'schema.sql').read_text(encoding='utf-8') + '\nBEGIN TRANSACTION;\n'
for table in ['roles','users','categories','makers','suppliers','units','products','statuses','pickup_points','orders','order_items']:
    cols = ','.join('quote('+r[1]+')' for r in db.execute('PRAGMA table_info('+table+')'))
    for vals in db.execute('SELECT '+cols+' FROM '+table):
        lines += 'INSERT INTO '+table+' VALUES ('+','.join(vals)+');\n'
    print(table,db.execute('SELECT count(*) FROM '+table).fetchone()[0])
(root/'store.sql').write_text(lines+'COMMIT;\n',encoding='utf-8')
sqlite3.connect(':memory:').executescript(lines+'COMMIT;')

