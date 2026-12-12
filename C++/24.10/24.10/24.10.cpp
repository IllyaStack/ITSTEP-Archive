#include <iostream>

using namespace std;

class MyClass {
public:
    bool value;

    MyClass(bool val) : value(val) {}


    bool operator&&(const MyClass& other) const {
        return value && other.value;
    }


    bool operator(const MyClass& other) const {
        return value  other.value;
    }


    bool operator!() const {
        return !value;
    }
};

int main() {
    MyClass obj1(true);
    MyClass obj2(false);


    if (obj1 && obj2) {
        cout << "Both conditions are true." << endl;
    }
    else {
        cout << "At least one condition is false." << endl;
    }


    if (obj1 || obj2) {
        cout << "At least one condition is true." << endl;
    }
    else {
        cout << "Both conditions are false." << endl;
    }

    if (!obj1) {
        cout << "The condition is false." << endl;
    }
    else {
        cout << "The condition is true." << endl;
    }

    return 0;
}