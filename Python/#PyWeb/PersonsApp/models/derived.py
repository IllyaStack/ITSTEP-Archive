from .base import Person

class Student(Person):
    
    def __init__(self, name: str, faculty: str, course: str):
        super().__init__(name)
        self._type = 'студент'
        self._faculty = faculty
        self._course = course

    def work(self) -> None:
        print("  Він - вчиться")

    def __str__(self):
        return super().__str__() + f'; {self._faculty}, {self._course}.'


class Teacher(Person):
    
    def __init__(self, name: str, department: str, subject: str):
        super().__init__(name)
        self._type = 'вчитель'
        self._department = department
        self._subject = subject

    def work(self) -> None:
        print(" Він - викладає")

    def __str__(self):
        return super().__str__() + f'; {self._department}, {self._subject}.'


class Manager(Person):
    
    def __init__(self, name: str, department: str, position: str):
        super().__init__(name)
        self._type = 'менеджер'
        self._department = department
        self._position = position

    def work(self) -> None:
        print("Він - керує")

    def __str__(self):
        return super().__str__() + f'; {self._department}, {self._position}.'
