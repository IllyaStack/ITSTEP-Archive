from flask import Flask, render_template, redirect, request, url_for
from web3 import Web3
#from web3.middleware.geth_poa import geth_poa_middleware
import json
import os

# 1
GANACHE_URL = 'http://127.0.0.1:7546'
w3 = Web3(Web3.HTTPProvider(GANACHE_URL))
#w3.middleware_onion.inject(geth_poa_middleware, layer=0)   # Включення підтримки Proof-of-Authority

# 2
if not w3.is_connected():
    print('Помилка підключення до блокчейну Ganache!')
    exit()
else:
    print('Блокчейн Ganach успішно підключено.')

# 3 
CONTRACT_ADDRESS = '0x65d887aC8ba6781D71DfacBdAd64AC2E90290BE3'
CONTRACT_ABI = json.loads("""
[
    {
      "inputs": [],
      "stateMutability": "nonpayable",
      "type": "constructor"
    },
    {
      "anonymous": false,
      "inputs": [
        {
          "indexed": true,
          "internalType": "address",
          "name": "from",
          "type": "address"
        },
        {
          "indexed": true,
          "internalType": "address",
          "name": "to",
          "type": "address"
        },
        {
          "indexed": false,
          "internalType": "uint256",
          "name": "amount",
          "type": "uint256"
        }
      ],
      "name": "PaymentSent",
      "type": "event"
    },
    {
      "anonymous": false,
      "inputs": [
        {
          "indexed": true,
          "internalType": "address",
          "name": "newRecipient",
          "type": "address"
        }
      ],
      "name": "RecipientAdded",
      "type": "event"
    },
    {
      "inputs": [],
      "name": "owner",
      "outputs": [
        {
          "internalType": "address payable",
          "name": "",
          "type": "address"
        }
      ],
      "stateMutability": "view",
      "type": "function"
    },
    {
      "inputs": [
        {
          "internalType": "uint256",
          "name": "",
          "type": "uint256"
        }
      ],
      "name": "recipients",
      "outputs": [
        {
          "internalType": "address",
          "name": "",
          "type": "address"
        }
      ],
      "stateMutability": "view",
      "type": "function"
    },
    {
      "stateMutability": "payable",
      "type": "receive"
    },
    {
      "inputs": [
        {
          "internalType": "address",
          "name": "_recipient",
          "type": "address"
        }
      ],
      "name": "addRecipient",
      "outputs": [],
      "stateMutability": "nonpayable",
      "type": "function"
    },
    {
      "inputs": [],
      "name": "getAllRecipients",
      "outputs": [
        {
          "internalType": "address[]",
          "name": "",
          "type": "address[]"
        }
      ],
      "stateMutability": "view",
      "type": "function"
    },
    {
      "inputs": [
        {
          "internalType": "address payable",
          "name": "_to",
          "type": "address"
        }
      ],
      "name": "sendPayment",
      "outputs": [],
      "stateMutability": "payable",
      "type": "function"
    }
]
""")

# 4
OWNER_ACCOUNT = w3.eth.accounts[0]
contract = w3.eth.contract(address=CONTRACT_ADDRESS, abi=CONTRACT_ABI)

# 5
app = Flask(__name__)


# Допоміжшні функції: 
# ===================
def get_account_balance(address: str) -> float:
    ''' Отримує баланс відправника в ETH '''
    # -> 
    balance_wei = w3.eth.get_balance(address)
    balance_eth = w3.from_wei(balance_wei, 'ether')
    # ->
    return balance_eth


def get_transaction_history(max_block=50):
    ''' Данна функція будле симулювати історію транзакцій '''

    history = []
    latest_block = w3.eth.block_number
    start_block = max(0, latest_block - max_block)

    for block_num in range(latest_block, start_block, -1):
        block = w3.eth.get_block(block_num, full_transactions=True)
        for tx in block.transactions:
            if tx.to == CONTRACT_ADDRESS or tx['from'] == OWNER_ACCOUNT:
                history.append({
                    'hash': tx.hash.hex(),
                    'from': tx['from'],
                    'to': tx.to,
                    'value': w3.from_wei(tx.value, 'ether'),
                    'block': block_num
                })
        try:
            events = contract.events.PaymentSent.get_logs(fromBlock=block_num, toBlock=block_num)
            for event in events:
                args = event.args
                history.append({
                    'hash': event.transactionHash.hex(),
                    'from': args['from'],
                    'to': args['to'],
                    'value': w3.from_wei(args['amount'], 'ether'),
                    'block': block_num,
                    'event': 'PaymentSent'
                })
        except Exception:
            pass

    history.sort(key=lambda x: x['block'], reverse=True)
    return history


# Точки підключення (маршрути/доступи):
# =====================================

@app.route('/', methods=['GET', 'POST'])
def index():
    ''' Головна сторінка: перегляд балансу, одержувачів та історії '''
    
    # 1
    message = None
    owner_balance = get_account_balance(OWNER_ACCOUNT)

    # 2
    try:
        recipients = contract.functions.getAllRecipients().call()
    except Exception as ex:
        recipients = ['Помилка зчитування списку отримувачів: ' + str(ex)]

    # 3
    transaction_history = get_transaction_history()

    # 4
    if request.method == 'POST':
        action = request.form.get('action')
        if action == 'add_recipient':
            new_address = request.form.get('recipient_address')
            if w3.is_address(new_address):
                try:
                    tx_hash = contract.functions.addRecipient(new_address).transact({'from': OWNER_ACCOUNT})
                    w3.eth.wait_for_transaction_receipt(tx_hash)
                    message = f'Одержувача {new_address} успішно збережено. TxHash: {tx_hash.hex()}'
                except Exception as ex:
                    message = f'Помилка додавання одержувача: {ex}'
            else:
                message = 'Ви ввели некоректну адресу одержувача!'
            # - >
            return redirect(url_for('index'))
    return render_template('index.html', 
                           owner_account=OWNER_ACCOUNT,
                           owner_balance=owner_balance,
                           recipients=recipients,
                           history=transaction_history,
                           message=message)            


@app.route('/send', method=['POST'])
def send_payment():
    ''' Маршрут для відправки платежу '''
    # ...
    pass


if __name__ == '__main__':
    app.run(debug=True)
