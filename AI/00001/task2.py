import numpy as np

# Генерація випадкових оцінок (4 студенти × 3 предмети)
grades = np.random.randint(60, 101, size=(4, 3))

# Середній бал кожного студента (по рядках)
student_averages = np.mean(grades, axis=1)

# Середній бал по кожному предмету (по стовпцях)
subject_averages = np.mean(grades, axis=0)

# Загальний середній бал групи
group_average = np.mean(grades)

# Студент з найвищим середнім балом
best_student = np.argmax(student_averages)

# Вивід
print("Матриця оцінок:\n", grades)
print("Середній бал кожного студента:", student_averages)
print("Середній бал по кожному предмету:", subject_averages)
print(f"Загальний середній бал групи: {group_average:.2f}")
print(f"Студент з найвищим середнім балом: Студент №{best_student + 1}")
