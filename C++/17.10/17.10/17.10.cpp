#include <iostream>
#include <cstring> 
using namespace std;

class BankAccount {
public:
    char accountNumber[50];
    int balance;

    BankAccount(const char* accountNumber, int balance) {
        strcpy(this->accountNumber, accountNumber);
        this->balance = balance;
    }

    void deposit(int amount) {
        balance += amount;
    }

    void withdraw(int amount) {
        if (balance >= amount) {
            balance -= amount;
        }
        else {
            cout << "Insufficient balance" << endl;
        }
    }
};

int main() {
    BankAccount account1("First ac", 1000);
    BankAccount account2("Seckond ac", 2000);

    account1.deposit(500);
    account2.withdraw(800);

    cout << "Balance of account 1: " << account1.balance << endl;
    cout << "Balance of account 2: " << account2.balance << endl;

    return 0;
}