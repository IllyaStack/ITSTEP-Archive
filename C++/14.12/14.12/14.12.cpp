#include <iostream>

using namespace std;

class Weapon {
public:
    Weapon(int damage, int distance) : damage(damage), distance(distance) {}

    virtual void Use() const = 0;
    virtual void Shoot() const = 0;
    virtual void Reload() const = 0;

protected:
    int damage;
    int distance;
};

class Gun : public Weapon {
public:
    Gun(int damage, int distance) : Weapon(damage, distance) {}

    void Use() const override {
        Shoot();
    }

    void Shoot() const override {
        cout << "Single shot fired! Damage: " << damage << ", Distance: " << distance << endl;
    }

    void Reload() const override {
        cout << "Reloading Gun..." << endl;
    }
};

class MachineGun : public Weapon {
public:
    MachineGun(int damage, int distance) : Weapon(damage, distance) {}

    void Use() const override {
        Shoot();
    }

    void Shoot() const override {
        cout << "Firing in burst! Damage: " << damage << ", Distance: " << distance << endl;
    }

    void Reload() const override {
        cout << "Reloading MachineGun..." << endl;
    }
};

class ShootGun : public Weapon {
public:
    ShootGun(int damage, int distance) : Weapon(damage, distance) {}

    void Use() const override {
        Shoot();
    }

    void Shoot() const override {
        cout << "Single shot fired from shotgun! Damage: " << damage << ", Distance: " << distance << endl;
    }

    void Reload() const override {
        cout << "Reloading ShootGun..." << endl;
    }
};

int main() {
    Gun gun(10, 50);
    MachineGun machineGun(8, 80);
    ShootGun shootGun(15, 30);

    gun.Use();
    machineGun.Use();
    shootGun.Use();

    return 0;
}