#include <iostream>

using namespace std;

class Calculator {
public:
    void run() {
        while (true) {
            printMenu();
            char choice = getChoice();

            switch (choice) {
            case '1':
                performOperation('+');
                break;
            case '2':
                performOperation('-');
                break;
            case '3':
                performOperation('*');
                break;
            case '4':
                performOperation('/');
                break;
            case '5':
                cout << "Exiting the calculator. Goodbye!\n";
                return;
            default:
                cout << "Invalid choice. Please enter a valid option.\n";
            }
        }
    }

private:
    void printMenu() const {
        cout << "Simple Calculator\n";
        cout << "1. Addition\n";
        cout << "2. Subtraction\n";
        cout << "3. Multiplication\n";
        cout << "4. Division\n";
        cout << "5. Exit\n";
    }

    char getChoice() const {
        cout << "Enter your choice (1-5): ";
        char choice;
        cin >> choice;

        while (choice < '1' || choice > '5') {
            cout << "Invalid input. Please enter a valid option (1-5): ";
            cin >> choice;
        }

        return choice;
    }

    double getOperand() const {
        double operand;
        cout << "Enter an operand: ";
        cin >> operand;

        while (cin.fail()) {
            cin.clear();
            cin.ignore(100, '\n');
            cout << "Invalid input. Please enter a valid number: ";
            cin >> operand;
        }

        return operand;
    }
    void performOperation(char operation) const {
        double operand1 = getOperand();
        double operand2;

        if (operation == '/' || operation == ' ') {
            do {
                operand2 = getOperand();
                if (operand2 == 0) {
                    cout << "Error: Division by zero is not allowed. Please enter a non-zero divisor.\n";
                }
            } while (operand2 == 0);
        }
        else {
            operand2 = getOperand();
        }

        switch (operation) {
        case '+':
            cout << "Result: " << operand1 + operand2 << "\n";
            break;
        case '-':
            cout << "Result: " << operand1 - operand2 << "\n";
            break;
        case ' ':
            cout << "Result: " << operand1 * operand2 << "\n";
            break;
        case '/':
            cout << "Result: " << operand1 / operand2 << "\n";
            break;
        default:
            cout << "Invalid operation.\n";
        }
    }
};

int main() {
    Calculator calculator;
    calculator.run();
    return 0;
}