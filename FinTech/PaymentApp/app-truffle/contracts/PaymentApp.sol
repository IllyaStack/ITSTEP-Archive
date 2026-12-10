// SPDX-License-Identifier: MIT
pragma solidity ^0.8.0;

contract PaymentApp {
    // 1 - Поле адреси власника контракту
    address payable public owner;

    // 2 - Масив одержувачів платежів:
    address[] public recipients;

    // 3 - Подія, що спрацьовує при успішному завершенні платежу:
    event PaymentSent(address indexed from, address indexed to, uint256 amount);

    // 4 - Подія, яка спрацьовує при успішному додаванні новго одержувача:
    event RecipientAdded(address indexed newRecipient);

    // 5 - Конструктор для ініціалізації ключових полів
    constructor() {
        owner = payable(msg.sender);
    }

    // 6 - Визначення модифікатора onlyOwner для маркування методів, доступних тільки власнику
    modifier onlyOwner(){
        require(msg.sender == owner, "Only owner can call this function.");
        _; // placeholder для основної функції
    }

    // 7 - Метод, який додає нову адресу до списку одержувачів:
    function addRecipient(address _recipient) public onlyOwner {
        require(_recipient != address(0), "Recipient address cannot be zero.");
        recipients.push(_recipient);
        emit RecipientAdded(_recipient);
    }

    // 8 - Метод, що повертає список усіх зареєстрованих одержувачів:
    function getAllRecipients() public view returns (address[] memory) {
        return recipients;
    }

    // 9 - Метод, який відправляє кошти (ETH) на задану адресу:
    function sendPayment(address payable _to) public payable onlyOwner{
        require(msg.value > 0, "Amount must be greater than zero.");
        (bool success, ) = _to.call{value: msg.value}("");
        require(success, "Payment failed.");
        emit PaymentSent(owner, _to, msg.value);
    }

    // 10 - Метод, який дозволяє контракту приймати будь-які зовнішні платежі в ETH:
    receive() external payable {
        // ---
    }
}