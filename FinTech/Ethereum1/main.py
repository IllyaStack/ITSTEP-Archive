from web3 import Web3


if __name__ == '__main__':
    # 1
    gas_price_in_gwei = 50  #  gwei (0.00000005 ETH)
    transaction_price_in_gas = 21000  #  gas 

    # 2
    price_in_wei = Web3.to_wei(gas_price_in_gwei, 'gwei')
    total_fee_in_weii = price_in_wei * transaction_price_in_gas

    # 3
    total_fee_in_ether = Web3.from_wei(total_fee_in_weii, 'ether')

    # 4
    print(f'Ціна газу (Gas Price): {gas_price_in_gwei} Gwei')
    print(f'Ціна газу у Wei: {price_in_wei} Wei')
    print(f'Кількість використаного газу (Gas Used): {transaction_price_in_gas} gas')

    # 5
    print('-' * 50)
    print(f'Загальна комісія у Wei: {total_fee_in_weii} Wei')
    print(f'Загальна комісяя у Ether: {total_fee_in_ether} ETH')
    print('-' * 50)
