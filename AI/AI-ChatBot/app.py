import os 
import time
import requests
import speech_recognition as sr
from gtts import gTTS
import pygame
from flask import Flask, render_template, jsonify

app = Flask(__name__)
pygame.mixer.init()

HF_TOKEN = ''
MODEL_ID = 'meta-llama/Llama-3.2-1B-Instruct'
API_URL = f'https://api-inference.huggingface.co/models/{MODEL_ID}'

headers = {
    'Authorization': f'Bearer {HF_TOKEN}'
}

chat_history = [
    {
        'role': 'system',
        'content': 'Ти приязний голосовий помічник. Відповідай українською мовою розгорнуто.'
    }
]


def query_huggingface(messages): 
    """Запит через новий Router API.""" 
    payload = { 
        "model": MODEL_ID, 
        "messages": messages, 
        "max_tokens": 200, 
        "stream": False 
        } 
    try: 
        response = requests.post(API_URL, headers=headers, json=payload) 
        if response.status_code == 200: 
            result = response.json() 
            return result['choices'][0]['message']['content'] 
        else: 
            print(f"Помилка: {response.text}") 
            return f"Помилка API: {response.status_code}" 
    except Exception as e: 
        return f"Помилка з'єднання: {str(e)}"


def speak(text):
    ''' Функція генерує голос та відтворює його. '''
    try:
        tts = gTTS(text=text, lang='uk')
        tts.save('reply.mp3')
        pygame.mixer.music.load('reply.mp3')
        pygame.mixer.music.play()

        while pygame.mixer.music.get_busy():
            time.sleep(0.1)
        pygame.mixer.music.unload()
        os.remove('reply.mp3')
    except Exception as ex:
        print(f'Помилка озвучування: {ex}')


def listen():
    ''' Функція записує голос та конвертує в текст. '''
    recognizer = sr.Recognizer()
    with sr.Microphone() as source:
        recognizer.adjust_for_ambient_noise(source, duration=0.5)
        print('Слухаю...')
        try:
            audio = recognizer.listen(source, timeout=5)
            return recognizer.recognize_google(audio, language='uk-UA')
        except:
            return None


@app.route('/')
def index():
    return render_template('index.html')


@app.route('/process', methods=['POST'])
def process():
    global chat_history
    user_text = listen()

    if not user_text:
        return jsonify({
            'user': '...',
            'bot': 'Я Вас не почув.'
        })
    
    chat_history.append({
        'role': 'user',
        'content': user_text
    })

    bot_response = query_huggingface(chat_history)
    chat_history.append({
        'role': 'bot',
        'content': bot_response
    })

    speak(bot_response)
    return jsonify({
        'user': user_text,
        'bot': bot_response
    })

if __name__ == '__main__':
    app.run(port=5050, debug=True)


