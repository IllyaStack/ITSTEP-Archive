#include <iostream>

using namespace std;

class Transport {
protected:
    const char* type;

public:
    Transport(const char* t) : type(t) {}

    void move() const {
        cout << type << " рухається\n";
    }
};

class Car : virtual public Transport {
public:
    Car() : Transport("Машина") {}

    void honk() const {
        cout << "Бііііі!\n";
    }
};

class Boat : virtual public Transport {
public:
    Boat() : Transport("Лодка") {}

    void floatOnWater() const {
        cout << "Лодка пливе по воді\n";
    }
};

class Amphibian : public Car, public Boat {
public:
    Amphibian() : Car(), Boat(), Transport("Амфібія") {}

    void moveOnLandAndWater() const {
        Car::move();
        Boat::move();
        cout << "Амфібія може рухатися як по суші, так і по воді\n";
    }
};

int main() {
    Amphibian amphibian;
    amphibian.moveOnLandAndWater();

    return 0;
}