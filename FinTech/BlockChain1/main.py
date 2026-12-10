from mylib.block import Block
from mylib.my_blockchain import MyBlockchain


if __name__ == '__main__':

      # Start:
      print('==============================================\n' \
            ' Створення та демонстрація простого блокчейну\n' \
            '==============================================')

      # Test 0
      '''
      test_block = Block(3, 'qwertyuiop1234567890', 
                         'Якість важливі дані -> ---------', 123)
      print(test_block) 
      '''

      # Test 1
      my_chain = MyBlockchain()
      my_chain.mine_new_block('Чому програмісти люблять темний режим? по світло притягує помилки!')
      my_chain.mine_new_block('Яку тварину програмісти кличуть постійно? Змію!')
      my_chain.mine_new_block('Програмування - це мистецтво розповідати комп`ютеру, що робити, і дивитися як він робить це неправильно.')

      # Test 2
      print('\n' + '=' * 50)
      print('СТРУКТУРА ПОВНОГО БЛОКЧЕЙНУ')
      print('=' * 50)

      # Test 3
      for block in my_chain.chain:
            print(block) 
            print('-' * 50)

      # Finish:
      print('\nПрограму завершено')
