class Student(object):

    def __init__(self, name, age, rate):
        self.__name = name
        self.__age = age
        self.__rate = rate

    def __str__(self):
        return f'{self.__name} - {self.__age} years; rate: {self.__rate}'

    def get_name(self):
        return self.__name

    def get_rate(self):
        return self.__rate

    def set_rate(self, new_rate):
        self.__rate = new_rate
