#include <iostream>
using namespace std;

class Fraction {
private:
    int numerator;
    int znamen;

public:
    Fraction(int num, int denom) : numerator(num), znamen(denom) {}

    Fraction operator+(const Fraction& other) {
        return Fraction(numerator * other.znamen + other.numerator * znamen, znamen * other.znamen);
    }

    Fraction operator-(const Fraction& other) {
        return Fraction(numerator * other.znamen - other.numerator * znamen, znamen * other.znamen);
    }

    Fraction operator(const Fraction& other) {
        return Fraction(numerator other.numerator, znamen * other.znamen);
    }

    Fraction operator/(const Fraction& other) {
        return Fraction(numerator * other.znamen, znamen * other.numerator);
    }

    void print() {
        cout << numerator << "/" << znamen << endl;
    }
};

int main() {
    Fraction f1(1, 2);
    Fraction f2(1, 3);

    Fraction sum = f1 + f2;
    Fraction difference = f1 - f2;
    Fraction product = f1 * f2;
    Fraction quotient = f1 / f2;

    cout << "Sum: ";
    sum.print();
    cout << "Difference: ";
    difference.print();
    cout << "Product: ";
    product.print();
    cout << "Quotient: ";
    quotient.print();

    return 0;
}