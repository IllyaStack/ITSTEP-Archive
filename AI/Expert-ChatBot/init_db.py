import sqlite3

def init_db():
    conn = sqlite3.connect('travel_agency.db')
    cursor = conn.cursor()

    cursor.execute('''
        CREATE TABLE IF NOT EXISTS tours (
            id INTEGER PRIMARY KEY AUTOINCREMENT, 
            destination TEXT NOT NULL, 
            price INTEGER NOT NULL, 
            is_hot BOOLEAN DEFAULT 0, 
            description TEXT
        )
    ''')

    cursor.execute('''
            CREATE TABLE IF NOT EXISTS bookings (
                id INTEGER PRIMARY KEY AUTOINCREMENT, 
                tour_id INTEGER NOT NULL, 
                client_name TEXT NOT NULL, 
                FOREIGN KEY (tour_id) REFERENCES tours(id)
            )
        ''')

    init_tours = [
        ('Париж, Франція', 25000, 0, 'Романтична подорож до міста вогнів з екскурсією до Ейфелевої вежі.'),
        ('Анталія, Туреччина', 18000, 1, 'Гарячий тур: "Все включено", готель 5 зірок на першій лінії.'),
        ('Рим, Італія', 22000, 0, 'Історичний тур: Колізей, Ватикан та найкраща італійська піца.'),
        ('Балі, Індонезія', 55000, 0, 'Екзотичний відпочинок серед джунглів та білосніжних пляжів.'),
        ('Краків, Польща', 85000, 1, 'Вікенд у старовинному місті. Гаряча пропозиція на найближчі дати.')
    ]

    cursor.executemany('''
        INSERT INTO tours (destination, price, is_hot, description)
        VALUES (?, ?, ?, ?) 
    ''', init_tours)

    conn.commit()
    conn.close()
    print('DB has successfully created :)')

if __name__ == '__main__':
    init_db()