#include <iostream>

using namespace std;

class Student {
public:
    Student(int id, int age) : id(id), age(age), next(nullptr) {}

    int getId() const {
        return id;
    }

    int getAge() const {
        return age;
    }

    void setNext(Student* nextStudent) {
        next = nextStudent;
    }

    Student* getNext() const {
        return next;
    }

private:
    int id;
    int age;
    Student* next;
};

class LinkedList {
public:
    LinkedList() : head(nullptr) {}

    ~LinkedList() {
        while (head) {
            Student* temp = head;
            head = head->getNext();
            delete temp;
        }
    }

    void addStudent(int id, int age) {
        Student* newStudent = new Student(id, age);
        newStudent->setNext(head);
        head = newStudent;
    }

    void displayStudents() const {
        Student* current = head;
        while (current) {
            cout << "Student ID: " << current->getId() << ", Age: " << current->getAge() << endl;
            current = current->getNext();
        }
    }

private:
    Student* head;
};

int main() {
    LinkedList studentList;

    studentList.addStudent(1, 20);
    studentList.addStudent(2, 22);
    studentList.addStudent(3, 21);

    cout << "List of Students:" << endl;
    studentList.displayStudents();

    return 0;
}