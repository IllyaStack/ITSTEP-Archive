#include <iostream>
using namespace std;

class Weapon {
public:
    virtual void attack() const = 0;
protected:
    int attackDistance;
    int damageLevel;
};

class Pistol : public Weapon {
public:
    Pistol() {
        attackDistance = 10;
        damageLevel = 5;
    }

    void attack() const override {
        cout << "Pistol attack! Distance: " << attackDistance << ", Damage: " << damageLevel << endl;
    }
};

class Rifle : public Weapon {
public:
    Rifle() {
        attackDistance = 50;
        damageLevel = 20;
    }

    void attack() const override {
        cout << "Rifle attack! Distance: " << attackDistance << ", Damage: " << damageLevel << endl;
    }
};

class Knife : public Weapon {
public:
    Knife() {
        attackDistance = 2;
        damageLevel = 10;
    }

    void attack() const override {
        cout << "Knife attack! Distance: " << attackDistance << ", Damage: " << damageLevel << endl;
    }
};

class Armor {
public:
    virtual void defend() = 0;
protected:
    int defenseLife;
};
class Shield : public Armor {
public:
    Shield() {
        defenseLife = 30;
    }

    void defend() override {
        cout << "Shield defends! Defense life: " << defenseLife << endl;
    }
};

class Helmet : public Armor {
public:
    Helmet() {
        defenseLife = 20;
    }

    void defend() override {
        cout << "Helmet defends! Defense life: " << defenseLife << endl;
    }
};

class User {
public:
    User(int health, int damageLevel, Weapon* weapon, Armor* armor, int speed)
        : health(health), damageLevel(damageLevel), weapon(weapon), armor(armor), speed(speed) {}

    void move() {
        cout << "User is moving." << endl;
    }

    void run() {
        cout << "User is running." << endl;
    }

    void useWeapon() {
        if (weapon) {
            weapon->attack();
        }
        else {
            cout << "No weapon equipped." << endl;
        }
    }

private:
    int health;
    int damageLevel;
    Weapon* weapon;
    Armor* armor;
    int speed;
};

int main() {
    Pistol pistol;
    Shield shield;

    User player(100, 10, &pistol, &shield, 5);

    player.move();
    player.useWeapon();
    player.run();

    return 0;
}