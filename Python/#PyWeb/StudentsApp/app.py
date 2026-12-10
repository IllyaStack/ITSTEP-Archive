import sqlite3 
from flask import Flask, render_template, request, redirect, url_for, g


app = Flask(__name__)


# =====================================================================

DATABASE = 'students.db'

# Функція для підключення до БД:
def get_db():
    db = getattr(g, '_database', None)
    if db is None:
        db = g._database = sqlite3.connect(DATABASE)
        db.row_factory = sqlite3.Row
    return db

# Функція для створення таблиць в БД:
def init_db():
    with app.app_context():
        db = get_db()
        cursor = db.cursor()
        cursor.execute('''
            CREATE TABLE IF NOT EXISTS students (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL UNIQUE,
                age INTEGER NOT NULL,
                rate REAL NOT NULL DEFAULT 0
            )
        ''')
        db.commit()
    print('База даних успішно ініціалізована')

# Автоматичне закриття з`єднання з БД: 
@app.teardown_appcontext
def close_connection(exception):
    db = getattr(g, '_database', None)
    if db is not None:
        db.close()

# Ініціалізуємо БД:
init_db()

# =====================================================================


@app.route('/')
def index():
    db = get_db()
    cursor = db.cursor()
    cursor.execute('SELECT * FROM students')
    students = cursor.fetchall()
    return render_template('index.html', students_list=students)


@app.route('/hello')
def hello():
    return render_template('hello.html')


@app.route('/add', methods=['POST'])
def add_student():
    if request.method == 'POST':
        name = request.form['name']
        age = request.form['age']
        rate = request.form['rate']
        # ->
        db = get_db()
        cursor = db.cursor()
        cursor.execute('''
            INSERT INTO students (name, age, rate) 
            VALUES (?, ?, ?)
        ''', (name, age, rate))
        db.commit()
    return redirect(url_for('index'))

@app.route('/delete/<int:student_id>', methods=['POST', 'GET'])
def delete_student(student_id):
    db = get_db()
    # ->
    cursor = db.cursor()
    cursor.execute('DELETE FROM students WHERE id = ?', (student_id,))
    db.commit()
    return redirect(url_for('index'))

if __name__ == '__main__':
    app.run(debug=True, port=80)
