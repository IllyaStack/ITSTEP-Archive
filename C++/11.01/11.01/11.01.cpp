#include <iostream>
#include <cstring>

using namespace std;

class String {
private:
    char* str;

public:
    String() : str(nullptr) {}

    String(const char* s) {
        try {
            if (s == nullptr)
                throw invalid_argument("Null pointer passed to String constructor");

            str = new char[strlen(s) + 1];
            strcpy(str, s);
        }
        catch (const exception& e) {
            cerr << "Exception caught: " << e.what() << endl;
            str = nullptr;
        }
    }

    ~String() {
        delete[] str;
    }

    void display() const {
        cout << str << endl;
    }
};

int main() {
    try {
        String str1(nullptr);
        String str2("Hello, World!");

        str1.display();
        str2.display();
    }
    catch (const exception& e) {
        cerr << "Exception caught in main: " << e.what() << endl;
    }

    return 0;
}