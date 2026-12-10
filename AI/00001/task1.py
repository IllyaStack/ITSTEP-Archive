import numpy as np

# Масив температур за тиждень
temperatures = np.array([18, 22, 19, 25, 21, 20, 23])

# Середня температура
average_temp = np.mean(temperatures)

# Максимальна та мінімальна
max_temp = np.max(temperatures)
min_temp = np.min(temperatures)

# Кількість днів вище середньої
days_above_avg = np.sum(temperatures > average_temp)

# Зворотний порядок
reverse_temps = temperatures[::-1]

# Вивід
print("Температури:", temperatures)
print(f"Середня температура: {average_temp:.2f}°C")
print(f"Максимальна: {max_temp}°C, Мінімальна: {min_temp}°C")
print("Днів вище середньої:", days_above_avg)
print("Зворотний порядок:", reverse_temps)
