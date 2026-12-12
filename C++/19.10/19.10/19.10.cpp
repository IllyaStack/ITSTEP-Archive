#include <iostream>
#include <cstring>
using namespace std;

class Student {
public:
    char* name;
    int ID;
    int* grades;
    int numGrades;

    Student(const char* name, int ID, int numGrades) {
        this->name = new char[strlen(name) + 1];
        strcpy(this->name, name);
        this->ID = ID;
        this->numGrades = numGrades;
        this->grades = new int[numGrades];
    }

    ~Student() {
        delete[] name;
        delete[] grades;
    }
};

int main() {
    const int Students = 3;
    Student** students = new Student * [Students];

    for (int i = 0; i < Students; i++) {
        char name[50];
        int ID, numGrades;
        cin.getline(name, 50);
        cin >> ID >> numGrades;
        cin.ignore();

        students[i] = new Student(name, ID, numGrades);
    }

    for (int i = 0; i < Students; i++) {
        cout << students[i]->name << " " << students[i]->ID << " " << students[i]->numGrades << endl;
    }

    for (int i = 0; i < Students; i++) {
        delete students[i];
    }
    delete[] students;

    return 0;
}