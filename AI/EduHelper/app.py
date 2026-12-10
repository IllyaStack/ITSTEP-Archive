import streamlit as st
import os
import re
from dotenv import load_dotenv
from youtube_transcript_api import YouTubeTranscriptApi

# --- Keyload ---
load_dotenv()
OS_API_KEY = os.getenv("OPENROUTER_API_KEY")

# --- Imports ---
from langchain_classic.chains import ConversationalRetrievalChain
from langchain_classic.chains.summarize import load_summarize_chain
from langchain_classic.memory import ConversationBufferMemory

from langchain_text_splitters import RecursiveCharacterTextSplitter
from langchain_core.prompts import PromptTemplate
from langchain_core.documents import Document

from langchain_community.document_loaders import PyPDFLoader, Docx2txtLoader
from langchain_community.vectorstores import FAISS
from langchain_community.embeddings import HuggingFaceEmbeddings

from langchain_openai import ChatOpenAI

# 1. OpenRouter settings
# ----------------------
FREE_MODEL = 'stepfun/step-3.5-flash:free'
BASE_URL = 'https://openrouter.ai/api/v1'

# 2. Func
# ----------------------
def get_video_id(url):
    pattern = r'(?:v=|\/|embed\/|youtu\.be\/)([0-9A-Za-z_-]{11})'
    match = re.search(pattern, url)
    return match.group(1) if match else None

# 3. Interface settings
# ---------------------
st.set_page_config(page_title='AI Study Master PRO', layout='wide')
if not OS_API_KEY:
    st.error('API key error')
    st.stop()

# 4. Memory initialize
# --------------------
if 'chat_history' not in st.session_state:
    st.session_state.chat_history = []
if 'vectorstore' not in st.session_state:
    st.session_state.vectorstore = None

# 5. UI:
# --------------------
st.title('AI Study Master PRO: Твій розумний репетитор')
st.sidebar.header('Параметри')
style = st.sidebar.selectbox('Стиль навчання:', ['Як професор', 'Як твій приятель'])

style_prompts = {
    'Як професор': 'Ви - професор. Пояснюйте терміни детально, структуруйте відповідь та будьте офіційним',
    'Як твій приятель': 'Ти - студент-відмінник. Пояснюй все просто, на пальцях, з гумором та сленгом',
}
 
# 6. Uploading data sources
# -------------------------
source = st.radio('Оберіть матеріали:', ['PDF Конспект', 'DOCX Конспект', 'YouTube Лекція'], horizontal=True)
all_docs = []

if source == 'PDF Конспект':
    file = st.file_uploader('Завантажити PDF', type='pdf')
    if file:
        # Зберігаємо файл тільки якщо він реально завантажений
        with open('temp.pdf', 'wb') as file_stream:
            file_stream.write(file.getbuffer())
        
        # Завантажуємо PDF ТІЛЬКИ тут, коли впевнені, що файл існує
        try:
            loader = PyPDFLoader('temp.pdf')
            all_docs = loader.load()
        except Exception as e:
            st.error(f"Помилка при читанні PDF: {e}")


elif source == 'DOCX Конспект':
    file = st.file_uploader('Завантажити DOCX', type='docx')
    if file:
        # Зберігаємо файл тільки якщо він реально завантажений
        with open('temp.docx', 'wb') as file_stream:
            file_stream.write(file.getbuffer())
        
        # Завантажуємо DOCX ТІЛЬКИ тут, коли впевнені, що файл існує
        try:
            loader = Docx2txtLoader('temp.docx')
            all_docs = loader.load()
        except Exception as e:
            st.error(f"Помилка при читанні docx: {e}")

elif source == 'YouTube Лекція':
    url = st.text_input('Вставсте посилання на YouTube') 
    if url:
        v_id=get_video_id(url)
        if v_id:
            try:
                api = YouTubeTranscriptApi()

                try:
                    ts_list=api.list(v_id)
                except:
                    ts_list=YouTubeTranscriptApi.list_transcript(v_id)

                # -> Choose of language
                try:
                    transcript = ts_list.find_transcript(['uk', 'en'])
                except:
                    available = list(ts_list._manually_created_transcripts + \
                                     list(ts_list._generated_transcripts.values()))
                    transcript = available[0]
                    
                data=transcript.fetch()

                full_text = ''
                for t in data:
                    if hasattr(t, 'text'):
                        full_text += t.text + ' '
                    else:
                        full_text += t['text'] + ' '

                if full_text.split():
                    all_docs = [Document(page_content=full_text.strip(), metadata={
                        'source': url,
                        'page': 0
                    })]
                    st.success(f'Success! Lang{transcript.language}')
            except Exception as ex:
                st.error(f'Subtitles error: {ex}')

# HOMEWORK                
elif source == 'Document':
    pass

# 6. Processing of knolage data
# -----------------------------
if all_docs:
    if st.button('Обробити і почати чат'):
        with st.spinner('Створюю векторну базу...'):
            splitter = RecursiveCharacterTextSplitter(chunk_size=1000, chunk_overlap=150)
            texts = splitter.split_documents(all_docs)
            embeddings = HuggingFaceEmbeddings(model_name='sentence-transformers/all-MiniLM-L6-v2')
            st.session_state.vectorstore = FAISS.from_documents(texts, embeddings)
            st.success('База знань готова до роботи!')

# 7. Управління чатом
# --------------------
if st.session_state.vectorstore:
    llm = ChatOpenAI(
        openai_api_key = OS_API_KEY,
        base_url=BASE_URL,
        model_name=FREE_MODEL,
        default_headers={
            'HTTP-Referer': 'http://localhost:8501',
            'X-Title': 'AI Study Masters'
        }
    )

    # -> Create memory controller:
    memory = ConversationBufferMemory(
        memory_key='chat_history',
        return_messages=True,
        output_key='answer'
    )

    qa_chain = ConversationalRetrievalChain.from_llm(
        llm=llm,
        retriever=st.session_state.vectorstore.as_retriever(search_kwargs={'k': 3}),
        memory=memory,
        return_source_documents=True
    )

    # -> Відображення повідомлень:
    st.divider()
    for msg in st.session_state.chat_history:
        with st.chat_message(msg['role']): 
            st.write(msg['content'])


    if query := st.chat_input('Запитай про щось, що має відношення з твоїми матеріалами...'):
        st.session_state.chat_history.append({
            'role': 'user',
            'content': query
        })

        with st.chat_message('user'):
            st.write(query)

        with st.chat_message('assistant'):
            try:
                full_query = f'{style_prompts[style]}\nПитання: {query}'
                res = qa_chain.invoke({'question': full_query})
                st.write(res['answer'])

                st.session_state.chat_history.append({
                    'role': 'assistant',
                    'content': res['answer']
                })

                with st.expander('Контекст із джерел'):
                    for doc in res['source_documents']:
                        st.caption(f'Джерело: {doc.metadata.get('source', 'PDF')} | { doc.page_content[:200]}...')

            except Exception as ex:
                st.error(f'Помилка моделі API: {ex}')

# 8 Additional extensions
st.sidebar.divider()
if st.sidebar.button('Швидкий конспект'):
    with st.spinner('Генерую...'):
        sum_chain = load_summarize_chain(llm, chain_type='map_reduce')
        summary = sum_chain.run(all_docs[:10])
        st.sidebar.info(summary)

if st.sidebar.button('Очистити історію'):
    st.session_state.chat_history = []
    st.rerun()