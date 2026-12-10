import os
import io
import json
import base64
import aiosqlite

from gtts import gTTS
from dotenv import load_dotenv
from fastapi.responses import HTMLResponse

from fastapi import FastAPI, WebSocket
from groq import AsyncGroq
from deepgram import DeepgramClient, LiveOptions, LiveTranscriptionEvents


load_dotenv()
GROQ_API_KEY = os.getenv('GROQ_API_KEY')
DEEPGRAM_API_KEY = os.getenv('DEEPGRAM_API_KEY')


app = FastAPI()
groq_client = AsyncGroq(api_key=GROQ_API_KEY)
dg_client = DeepgramClient(DEEPGRAM_API_KEY)


DB_PATH = 'travel_agency.db'


async def text_to_speech_base64(text: str):
    # Очищаємо текст від зайвих символів на перевіряємо на порожність:
    if not text or not str(text).strip():
        print('Попередження: текст для озвучування - порожній!')
        return None
    try:
        tts = gTTS(text=str(text), lang='uk')
        fp = io.BytesIO()
        tts.write_to_fp(fp)
        fp.seek(0)
        return base64.b64encode(fp.read()).decode('utf-8')
    except Exception as ex:
        print(f'Помилка gTTS: {ex}')
        return None


async def fetch_tours_from_db(search_query=None):
    # Асинхронне отримання даних про тури з бази:
    async with aiosqlite.connect(DB_PATH) as db:
        if search_query:
            cursor = await db.execute(
                'SELECT destination, price, description FROM tours WHERE destination LIKE ? OR description LIKE ?'
                (f'%{search_query}%', f'%{search_query}%')
            )
        else:
            cursor = await db.execute('SELECT destination, price, description FROM tours LIMIT 3')

        rows = await cursor.fetchall()
        return '\n'.join([f'{r[0]} за {r[1]} грн: {r[2]}' for r in rows])


async def save_booking(client_name, destination):
    # Автоматичне створення запису про бронювання:
    async with aiosqlite.connect('travel_agency.db') as db:
        cursor = await db.execute(
            'SELECT id FROM tours WHERE destination LIKE ?',
            (f'%{destination}%',)
        )
        tour = await cursor.fetchone()

        if tour:
            await db.execute(
                'INSERT INTO bookings (tour_id, client_name) VALUES (?, ?)',
                (tour[0], client_name)
            )
            await db.commit()
            return True
        return False


async def get_ai_response(user_text, 
                          tours_context='Інформація про тури до Єгипту та Туреччини'):
    print(f'--- Запит до AI з текстом: {user_text} ---')

    try:
        prompt = f'''
            Ти професійний менеджер туристичної агенції "Mandry UA".
            Використовуй наступний контекст про тури: {tours_context}.
            Користувач запитує: "{user_text}".

            Твоя відповідь має бути короткою (2-3 речення), чіткою, ввічливою(по можливості) та українською мовою.
            Обов'язково поверни відповідь у форматі JSON з ключем "reply"
            Приклад: {{"reply": "Текст твоєї відповіді"}}
        '''

        completion = await groq_client.chat.completions.create(
            model='llama-3.1-8b-instant',
            messages=[{'role': 'user', 'content': prompt}],
            response_format={ 'type': 'json_object' }
        )

        raw_content = completion.choices[0].message.content
        print(f'DEBUG (сира відповідь) {raw_content}')

        try: 
            data = json.loads(raw_content)
            text_result = data.get('reply', '')

            if not text_result and isinstance(data, dict):
                text_result = list(data.values())[0]
            
            return str(text_result)
        
        except json.JSONDecodeError:
            print('Попередження: ШІ повернув не JSON, повертаю сирий текст.')
            return raw_content.strip()
        
    except Exception as ex:
        print(f'Помилка в функції <get_ai_response()>: {ex}')
        return 'Вибачте, виникла технічна помилка в роботі ШІ.'


@app.get('/')
async def test_endpoint():
    return {
        'Application': 'AI Site Assistant',
        'TechStack': 'FastAPI + WebSockets'
    }


@app.get('/start')
async def start_point():
    with open('templates/index.html', 'r', encoding='utf-8') as file_stream:
        return HTMLResponse(content=file_stream.read())


@app.websocket('/ws/audio')
async def websocket_endpoint(webSocket: WebSocket):
    # 1
    await webSocket.accept()

    # 2
    dg_connection = dg_client.listen.asynclive.v('1')

    # 3
    async def on_message(self, result, **kwarqs):
        sentence = result.channel.alternatives[0].transcript.strip()

        if result.is_final and sentence:
            if result.speech_final:
                print(f'Фінальна фраза: {sentence}')
                try:
                    text_to_send = await get_ai_response(sentence)
                    if text_to_send:
                        audio_base64 = await text_to_speech_base64(text_to_send)
                        await webSocket.send_json({
                            'text': text_to_send,
                            'audio': audio_base64
                        })
                except Exception as ex:
                    print(f'Помилка: {ex}')
    
    # 4
    dg_connection.on(LiveTranscriptionEvents.Transcript, on_message)

    # 5
    options = LiveOptions(
        model='nova-2',
        language='uk',
        smart_format=True,
        sample_rate=48000,
        interim_results=False,
        endpointing='300'
    )

    # 6
    if await dg_connection.start(options) is False:
        print('Не вдалося підключитись до Deepgram')
        return
    
    # 7
    try:
        while True:
            data = await webSocket.receive_bytes()
            await dg_connection.send(data)
    except Exception as ex:
        print(f'Помилка: {ex}')
    finally:
        await dg_connection.finish()


if __name__ == '__main__':
    import uvicorn
    uvicorn.run(app, host='0.0.0.0', port='5050')
