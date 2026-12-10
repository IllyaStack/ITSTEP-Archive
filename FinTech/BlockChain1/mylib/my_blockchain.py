from mylib.block import Block
import time

''' Показник складності алгоритму обчислення Proof-of-work '''
DIFFICULTY = 6 # Випадкова генерація хеш-коду із 4 першими нулями


class MyBlockchain:
    ''' Керує динамічним лініним ланцюжком блоків '''


    def __init__(self):
        self._chain = []
        self.create_genesis_block()


    @property
    def chain(self):
        return self._chain


    def create_genesis_block(self):
        ''' Створює початковий (генезис) блок і додає його до порожнього блокчейна '''
        genesis_block = Block(0, '0', 'Початок мого блокчейну - і нехай хеші будуть з Вами!')
        self._chain.append(genesis_block)
        print('Генезис-блок створено')


    def get_last_block(self):
        ''' Це метод який повертає останній блок в блокчейн '''
        return self._chain[-1]
    

    def proof_of_work(self, block):
        ''' Реалізація алгоритму підтвердження роботи - підбирає хеш відповідно до вимог DIFFICULTY '''
        target = '0' * DIFFICULTY 

        while not block.hash.startswith(target):
            block.nonce += 1
            block.hash = block.calculate_hash()

        return block.hash
    
    
    def mine_new_block(self, data):
        ''' Створює новий блок, виконує робочу обчислення (PoW) і додає його до ланцюга '''
        last_block = self.get_last_block()
        new_index = last_block.index + 1
        previous_hash = last_block.hash

        print(f'\n> Починаємо майнінг блоку #{new_index} з даними: {data[:20]}...')
        new_block = Block(new_index, previous_hash, data)

        start_time = time.time()
        final_hash = self.proof_of_work(new_block)

        self._chain.append(new_block)
        end_time = time.time()

        print(f'  Блок #{new_index} успішно додано до блокчейну!')
        print(f'  Обчислений хеш: {final_hash}')

        duration = end_time - start_time
        print(f'  Час майнінгу: {duration:.4f} секунд')
