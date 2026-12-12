#include <iostream>

using namespace std;

int main()
{
    int choice;
    do {
        cout << "Hello World!\nHow are you?\n\t1-Good\t2-Bad\t0-bye\n";
        cin >> choice;
    } while (choice > 2|| choice < 0);

    if (choice == 1)
        cout << "ok";
    else if (choice == 2)
        cout << "bad";
    else if (choice != 0)
        cout << "out of range, repeat";
}