import numpy as np

# Створення масивів
a = np.arange(1, 6)        # [1 2 3 4 5]
b = np.arange(10, 51, 10)  # [10 20 30 40 50]

# Арифметичні операції
addition = a + b
subtraction = a - b
multiplication = a * b
division = a / b

# Скалярний добуток
dot_product = np.dot(a, b)

# Піднесення до квадрату
a_squared = a ** 2

# Булевий масив
greater_than_25 = b > 25

# Вивід
print("Масив A:", a)
print("Масив B:", b)

print("Додавання:", addition)
print("Віднімання:", subtraction)
print("Множення:", multiplication)
print("Ділення:", division)

print("Скалярний добуток:", dot_product)
print("A в квадраті:", a_squared)
print("B > 25:", greater_than_25)
