from models.base import Person
from models.derived import Student, Teacher, Manager

if __name__ == '__main__':
    # 1
    persons = [
        Student('Петренко', 'Розробка ПЗ', '3-й курс'),
        Teacher('Вадим','Python','PyWeb'),
        Manager('Андрій','DeanOffice','Консультант')
    ]

    # 2
    for p in persons:
        print(f'\n> {p}')
        p.work()

    # 3
    print('\nFinish')
