import sqlite3
from flask import Flask, render_template, request, redirect, url_for, g


app = Flask(__name__)


# =====================================================================

DATABASE = 'books.db'

def get_db():
    db = getattr(g, '_database', None)
    if db is None:
        db = g._database = sqlite3.connect(DATABASE)
        db.row_factory = sqlite3.Row
    return db


def init_db():
    with app.app_context():
        db = get_db()
        cursor = db.cursor()
        cursor.execute('''
            CREATE TABLE IF NOT EXISTS books (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                title TEXT NOT NULL UNIQUE,
                author TEXT NOT NULL UNIQUE,
                rate REAL NOT NULL DEFAULT 0
            )
        ''')
        db.commit()
    print('Database success initialized')


@app.teardown_appcontext
def close_connection(exception):
    db = getattr(g, '_database', None)
    if db is not None:
        db.close()


init_db()

# =====================================================================


@app.route('/')
def index():
    db = get_db()
    cursor = db.cursor()
    cursor.execute('SELECT * FROM books')
    books = cursor.fetchall()
    return render_template('index.html', books_list = books)

if __name__ == '__main__':
    app.run(debug=True, port=80)