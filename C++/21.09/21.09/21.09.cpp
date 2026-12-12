#include <iostream>
#include <cstring>

using namespace std;

const int MAX_STUDENTS = 100;

struct Student {
    int id;
    char name[50];
};

Student students[MAX_STUDENTS];
int numStudents = 0;

void addStudent() {
    if (numStudents < MAX_STUDENTS) {
        Student newStudent;

        cout << "Enter student ID: ";
        cin >> newStudent.id;

        bool idExists = false;
        for (int i = 0; i < numStudents; i++) {
            if (students[i].id == newStudent.id) {
                idExists = true;
                break;
            }
        }

        if (idExists) {
            cout << "A student with this ID already exists.";
            return;
        }

        cout << "Enter student name: ";
        cin.ignore();
        cin.getline(newStudent.name, sizeof(newStudent.name));

        students[numStudents] = newStudent;
        numStudents++;

        cout << "Student added successfully.";
    }
    else {
        cout << "Maximum number of students reached.";
    }
}
void sortStudents() {
    for (int i = 0; i < numStudents - 1; i++) {
        for (int j = 0; j < numStudents - i - 1; j++) {
            if (std::strcmp(students[j].name, students[j + 1].name) > 0) {
                Student temp = students[j];
                students[j] = students[j + 1];
                students[j + 1] = temp;
            }
        }
    }

    cout << "Student list sorted by name.";
}

void editStudent() {
    int targetID;
    cout << "Enter student ID to edit: ";
    cin >> targetID;

    int index = -1;
    for (int i = 0; i < numStudents; i++) {
        if (students[i].id == targetID) {
            index = i;
            break;
        }
    }

    if (index != -1) {
        cout << "Choose the field to edit:";
        cout << "1. Name";
        int choice;
        cin >> choice;

        if (choice == 1) {
            cout << "Enter the new name: ";
            cin.ignore();
            cin.getline(students[index].name, sizeof(students[index].name));
            cout << "Name field updated successfully.";
        }
        else {
            cout << "Invalid choice.";
        }
    }
    else {
        cout << "Student with this ID not found.";
    }
}
void displayStudents() {
    if (numStudents == 0) {
        cout << "No students to display.";
        return;
    }

    cout << "List of students:";
    for (int i = 0; i < numStudents; i++) {
        cout << "ID: " << students[i].id << ", Name: " << students[i].name;
    }
}

int main() {
    while (true) {
        cout << "Menu:";
        cout << "1. Add a student";
        cout << "2. Sort students by name";
        cout << "3. Edit a student";
        cout << "4. Display all students";
        cout << "5. Exit";

        int choice;
        cin >> choice;

        switch (choice) {
        case 1:
            addStudent();
            break;
        case 2:
            sortStudents();
            break;
        case 3:
            editStudent();
            break;
        case 4:
            displayStudents();
            break;
        case 5:
            return 0;
        default:
            cout << "Invalid choice.";
        }
    }

    return 0;
}