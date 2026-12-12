#include <iostream>
using namespace std;

class Unit
{
private:
    int ID;
    int levelHeals;
    int poverUnit;

public:

    Unit()
    {
        ID = 0;
        levelHeals = 0;
        poverUnit = 0;
    }

    void move()
    {
        cout << "I move\n";
    }

    void run()
    {
        cout << "I run\n";
    }

    void speak()
    {
        cout << "I speak\n";
    }
};

int main()
{
    Unit first;
    first.move();
    first.run();
    first.speak();
}