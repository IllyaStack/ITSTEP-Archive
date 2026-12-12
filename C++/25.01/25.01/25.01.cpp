#include <iostream>

using namespace std;

class Shape {
public:
    virtual void draw() const {
        cout << "Drawing a shape\n";
    }
};

class Circle : public Shape {
public:
    void draw() const override {
        cout << "Drawing a circle\n";
    }
};

class Square : public Shape {
public:
    void draw() const override {
        cout << "Drawing a square\n";
    }
};

class Triangle : public Shape {
public:
    void draw() const override {
        cout << "Drawing a triangle\n";
    }
};

int main() {
    Circle circle;
    Shape* shapePointer = &circle;


    Circle* circlePointer = static_cast<Circle>(shapePointer);


    Shape anotherShapePointer = new Circle();
    Circle* anotherCirclePointer = static_cast<Circle>(anotherShapePointer);


    const int arraySize = 3;
    Shape shapes[arraySize];
    shapes[0] = new Circle();
    shapes[1] = new Square();
    shapes[2] = new Triangle();

    for (int i = 0; i < arraySize; ++i) {
        shapes[i]->draw();
        delete shapes[i];
    }

    return 0;
}