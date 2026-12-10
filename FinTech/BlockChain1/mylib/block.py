import hashlib
import time
import json


class Block:  
    ''' Представляє окермий блок у блокчейні '''


    def __init__(self, index, previous_hash, data, nonce=0):
        # srand(time(0)) => rand() C++
        self._index = index
        self._timestamp = time.time()
        self._data = data
        self._previous_hash = previous_hash
        self._nonce = nonce
        self._hash = self.calculate_hash()


    @property
    def hash(self):
        return self._hash


    @hash.setter
    def hash(self, new_hash):
        self._hash = new_hash


    @property
    def index(self):
        return self._index


    @property
    def nonce(self):
        return self._nonce
    

    @nonce.setter
    def nonce(self, new_nonce):
        self._nonce = new_nonce


    def calculate_hash(self):
        ''' SHA-256 хеш-код для блоку, що створюється  '''
        # Створюємо рядок із всіх параметрів блоку:
        block_string = json.dumps({
            'index': self._index,
            'timestamp': self._timestamp,
            'data': self._data,
            'previous_hash': self._previous_hash,
            'nonce': self._nonce
        }, sort_keys=True).encode()
    
        # Обчислюємо хеш:
        result_hash = hashlib.sha256(block_string).hexdigest()
    
        # ->
        return result_hash


    def __str__(self):
        ''' Метод рядкового представлення атрибутів блоку '''
        return (
            f'--- БЛОК #{self._index}\n'
            f'  Час: {time.ctime(self._timestamp)}\n'
            f'  Дані транзакції: {self._data}\n'
            f'  Хеш попереднього блоку: {self._previous_hash[:10]}...\n'
            f'  Задане значення параметру обчислень: {self._nonce}\n'
            f'  Розрахований хеш-код блоку: {self._hash}\n'
        )
