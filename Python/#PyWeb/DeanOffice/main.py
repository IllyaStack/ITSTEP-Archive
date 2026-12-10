from lib import Student

if __name__ == '__main__':
    print('start')

    # 1
    s1 = Student('Pupchenko', 21, 7.5)
    print(s1.get_name())
    
    # 2
    print(s1.get_rate())
    s1.set_rate(8.7)
    print(s1.get_rate())

    # 3
    print(s1)

    print('finish')
