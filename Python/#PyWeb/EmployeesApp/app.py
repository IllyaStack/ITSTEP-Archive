from flask import Flask, render_template, request, redirect, url_for
from flask_sqlalchemy import SQLAlchemy 
from datetime import datetime


# 1 - Flask Settings: 
# ====================
app = Flask(__name__)
app.config['SQLALCHEMY_DATABASE_URI'] = 'sqlite:///employees.db'
app.config['SQLALCHEMY_TRACK_NOTIFICATIONS'] = False
db = SQLAlchemy(app)


# 2 - Data-models:
# =================
class Department(db.Model):
    __tablename__ = 'departments'
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), unique=True, nullable=False) 
    employees = db.relationship('Employee', backref='department', lazy=True)

    # public virtual List<Employee> Employees { get; set; } !!C#!!


class Position(db.Model):
    __tablename__ = 'positions'
    id = db.Column(db.Integer, primary_key=True)
    name = db.Column(db.String(100), unique=True, nullable=False) 
    employees = db.relationship('Employee', backref='position', lazy=True)


class Employee(db.Model):
    __tablename__ = 'employees'
    id = db.Column(db.Integer, primary_key=True)
    first_name = db.Column(db.String(100), nullable=False) 
    last_name = db.Column(db.String(100), nullable=False)
    birthday = db.Column(db.Date, nullable=False) 
    email = db.Column(db.String(50), unique=True, nullable=False)
    phone = db.Column(db.String(20), unique=True, nullable=False)
    department_id = db.Column(db.Integer, db.ForeignKey('departments.id'), nullable=False)
    position_id = db.Column(db.Integer, db.ForeignKey('positions.id'), nullable=False)


    def __repr__(self):
        return f'<Employee {self.first_name} {self.last_name}>'
    

# 3 - End Points to the site pages:
# ==================================
@app.route('/')
def index():
    return render_template('index.html', employees=Employee.query.all())


@app.route('/add_employee', methods=['GET', 'POST'])
def add_employee():
    if request.method == 'GET':
        return render_template('add_employee.html',
                               departments=Department.query.all(),
                               positions=Position.query.all())
    elif request.method == 'POST':
        dob_str = request.form['birthday']
        dob = datetime.strftime(dob_str, '%Y-%m-%d').date()
        new_employee = Employee(
            first_name=request.form['first_name'],
            last_name=request.form['last_name'],
            birthday=dob,
            email=request.form['email'],
            phone=request.form['phone'],
            department_id=request.form['department_id'],
            position_id=request.form['position_id']
        )
        db.session.add(new_employee)
        db.session.commit()
        # db.Employees.Add(new_employee):
        # db.SaveChanges(); !!C#!!
        return redirect(url_for('index'))


@app.route('/edit_employee/<int:employee_id>', methods=['GET', 'POST'])
def edit_employee(employee_id: int):
    # employee = Employee.query.get_or_404(employee_id) the same result as on the line 85, but a bit harder
    if request.method == 'GET':
        return render_template('add_employee.html',
                               employee=Employee.query.get(employee_id),
                               departments=Department.query.all(),
                               positions=Position.query.all())
    elif request.method == 'POST':
        dob_str = request.form['birthday']
        dob = datetime.strftime(dob_str, '%Y-%m-%d').date()
        employee=Employee.query.get(employee_id)
        # ->
        employee.first_name=request.form['first_name'],
        employee.last_name=request.form['last_name'],
        employee.birthday=dob,
        employee.email=request.form['email'],
        employee.phone=request.form['phone'],
        employee.department_id=request.form['department_id'],
        employee.position_id=request.form['position_id']
        # ->
        db.session.commit()
        return redirect(url_for('index'))


@app.route('/delete_employee/<int:employee_id>')
def delete_employee(employee_id: int):
    employee = Employee.query.get(employee_id)
    db.session.delete(employee)
    db.session.commit()
    return redirect(url_for('index'))


@app.route('/departments', methods=['GET', 'POST'])
def departments():
    if request.method == 'POST':
        new_department = Department(name=request.form['name'])
        db.session.add(new_department)
        db.session.commit()
    return render_template('departments.html', departments=Department.query.all())


@app.route('/positions', methods=['GET', 'POST'])
def positions():
    if request.method == 'POST':
        new_position = Position(name=request.form['name'])
        db.session.add(new_position)
        db.session.commit()
    return render_template('positions.html', positions=Position.query.all())


# Entry Point:
# =============
if __name__ == '__main__':
    with app.app_context():
        db.create_all()
        if not Department.query.first():
            db.session.add_all([
                Department(name='IT'),
                Department(name='HR'),
                Department(name='Finance')
            ])
            db.session.add_all([
                Position(name='Developer'),
                Position(name='Manager'),
                Position(name='Analyst')
            ])
            db.session.commit()
    app.run(debug=True, port=80)
