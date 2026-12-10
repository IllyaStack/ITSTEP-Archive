import os
from deep_translator import GoogleTranslator

def main():
    # Файл, куди будуть записуватися слова
    filename = "vocabulary.txt"
    
    # Ініціалізуємо перекладач (з англійської 'en' на українську 'uk')
    translator = GoogleTranslator(source='en', target='uk')
    
    print("=" * 50)
    print("  📓 ТВІЙ ІНТЕРАКТИВНИЙ СЛОВНИЧОК ЗАПУЩЕНО!  ")
    print("=" * 50)
    print("👉 Вводь слово або фразу англійською.")
    print("👉 Щоб завершити роботу, просто натисни Enter на порожньому рядку.")
    print(f"📝 Усі записи зберігаються у файл: {os.path.abspath(filename)}\n")

    # Відкриваємо файл у режимі 'a' (append — додавання в кінець файлу)
    # Вказуємо utf-8, щоб українські літери відображалися коректно
    with open(filename, "a", encoding="utf-8") as file:
        while True:
            # Отримуємо введення від користувача та прибираємо зайві пробіли
            user_input = input("English: ").strip()
            
            # Якщо користувач просто натиснув Enter — виходимо з циклу
            if not user_input:
                print("\n👋 Запис завершено! Твій словничок оновлено.")
                break
            
            try:
                # Перекладаємо текст
                translation = translator.translate(user_input)
                
                # Формуємо рядок для запису: Слово — Переклад
                entry = f"{user_input} — {translation}\n"
                
                # Записуємо рядок у блокнот
                file.write(entry)
                
                # Виводимо результат у консоль для підтвердження
                print(f"💾 Збережено: {user_input} -> {translation}\n")
                
            except Exception as e:
                print(f"❌ Ой, щось пішло не так під час перекладу: {e}\n")

if __name__ == "__main__":
    main()