import streamlit as st
from web3 import Web3
import os


RPC_URL = 'http://127.0.0.1:7545'


@st.cache_resource
def get_web3_connection():
    ''' Функція, яка встановлює та перевіряє з'єднання з блокчейном '''
    try:
        w3 = Web3(Web3.HTTPProvider(RPC_URL))
        if not w3.is_connected():
            st.error(f'Не вдалося підключитися до Ganache на {RPC_URL}')
            return None
        else:
            return w3
    except Exception as ex:
        st.error(f'Помилка підключення Web3: {ex}')
        return None


w3 = get_web3_connection()


def send_eth_transaction(private_key: str, receiver_address: str, amount_eth: float) -> tuple:
    ''' Функція, яка створює, підписує транзакцію, та надсилає кошти на заданий гаманець '''
    try:
        if not w3:
            return 'Не вдалося підключитися до Ganache', None
        else:
            # 1. Підготовка даних:
            sender_account = w3.eth.account.from_key(private_key)
            sender_address = sender_account.address
            # ->
            amount_wei = w3.to_wei(amount_eth, 'ether')
            nonce = w3.eth.get_transaction_count(sender_address)
            gas_price = w3.eth.gas_price
            # ->
            balance = w3.eth.get_balance(sender_address)
            if balance < amount_wei + 21000 * gas_price:
                return f'Недостатньо коштів на балансі відправника ({w3.from_wei(balance, 'ether')})', None
            
            # 2. Створення словника транзакції:
    except:
        pass
