# офіційний образ Python
FROM python:3.13.5-slim-buster

#Визначаємо робочу директорію
WORKDIR /app

#копіюємо файл із залежностями
COPY requirements.txt .

#Інсталюємо бібліотеки до контейнера
RUN pip intsall --no-cache-dir -r requirements.txt

#копіюємо весь код додатку до контейнеру
COPY . .

#відкриваємо порт FastAPI
EXPOSE 8000

#Запуск FastAPI за допомогою асинхроного серверу Uvicorn
CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port" "8000"]