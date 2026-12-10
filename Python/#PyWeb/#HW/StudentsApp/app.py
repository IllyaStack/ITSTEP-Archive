from flask import Flask, render_template, request, redirect, url_for
from flask_sqlalchemy import SQLAlchemy
from datetime import datetime


# 1 - Flask Settings: 
# ====================
app = Flask(__name__)
app.config['SQLALCHEMY_DATABASE_URI'] = 'sqlite:///employees.db'
app.config['SQLALCHEMY_TRACK_NOTIFICATIONS'] = False
db = SQLAlchemy(app)


# 2 - Models:
# ============
class Student(db.Model):
    __tablename__ = 'students'
    id = db.Column(db.Integer, primary_key=True)
    first_name = db.Column(db.String(100), nullable=False) 
    last_name = db.Column(db.String(100), nullable=False)
    birthday = db.Column(db.Date, nullable=False) 
    email = db.Column(db.String(50), unique=True, nullable=False)
    phone = db.Column(db.String(20), unique=True, nullable=False)
    group_id = db.Column(db.Integer, db.ForeignKey('groups.id'), nullable=False)
    faculty_id = db.Column(db.Integer, db.ForeignKey('faculties.id'), nullable=False)


    def __repr__(self):
        return f'<Student {self.first_name} {self.last_name}>'


class Group(db.Model):
    __tablename__ = 'groups'
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), unique=True, nullable=False) 
    students = db.relationship('Student', backref='groups', lazy=True)


class Faculty(db.Model):
    __tablename__ = 'faculties'
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), unique=True, nullable=False) 
    students = db.relationship('Student', backref='faculties', lazy=True)


# 3 - End Points to the site pages:
# ==================================
@app.route('/')
def index():
    return render_template('index.html', students=Student.query.all())


@app.route('/add_student', methods=['GET', 'POST'])
def add_student():
    if request.method == 'GET':
        return render_template('add_student.html',
                               groups=Group.query.all(),
                               faculties=Faculty.query.all())
    elif request.method == 'POST':
        dob_str = request.form['birthday']
        dob = datetime.strftime(dob_str, '%Y-%m-%d').date()
        new_student = Student(
            first_name=request.form['first_name'],
            last_name=request.form['last_name'],
            birthday=dob,
            email=request.form['email'],
            phone=request.form['phone'],
            group_id=request.form['group_id'],
            faculty_id=request.form['faculty_id']
        )
        db.session.add(new_student)
        db.session.commit()
        return redirect(url_for('index'))


@app.route('/edit_student/<int:student_id>', methods=['GET', 'POST'])
def edit_student(student_id: int):
    if request.method == 'GET':
        return render_template('add_employee.html',
                               student=Student.query.get(student_id),
                               groups=Group.query.all(),
                               faculties=Faculty.query.all())
    elif request.method == 'POST':
        dob_str = request.form['birthday']
        dob = datetime.strftime(dob_str, '%Y-%m-%d').date()
        student=Student.query.get(student_id)
        # ->
        student.first_name=request.form['first_name'],
        student.last_name=request.form['last_name'],
        student.birthday=dob,
        student.email=request.form['email'],
        student.phone=request.form['phone'],
        student.group_id=request.form['group_id'],
        student.faculty_id=request.form['faculty_id']
        # ->
        db.session.commit()
        return redirect(url_for('index'))


@app.route('/delete_student/<int:student_id>')
def delete_student(student_id: int):
    student = Student.query.get(student_id)
    db.session.delete(student)
    db.session.commit()
    return redirect(url_for('index'))


@app.route('/groups', methods=['GET', 'POST'])
def groups():
    if request.method == 'POST':
        new_group = Group(name=request.form['name'])
        db.session.add(new_group)
        db.session.commit()
    return render_template('groups.html', groups=Group.query.all())


@app.route('/faculty', methods=['GET', 'POST'])
def faculty():
    if request.method == 'POST':
        new_faculty = Faculty(name=request.form['name'])
        db.session.add(new_faculty)
        db.session.commit()
    return render_template('faculty.html', faculties=Faculty.query.all())


# Entry Point:
# =============
if __name__ == '__main__':
    with app.app_context():
        db.create_all()
        if not Group.query.first():
            db.session.add_all([
                Group(name='A1'),
                Group(name='B1'),
                Group(name='C1')
            ])
            db.session.add_all([
                Faculty(name='Front-End Developer'),
                Faculty(name='Back-End Developer'),
                Faculty(name='Manager')
            ])
            db.session.commit()
    app.run(debug=True, port=80)
