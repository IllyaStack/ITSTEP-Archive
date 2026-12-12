#include <iostream>
#include <string>

using namespace std;

class Note {
public:
    string text;


    Note() : text("") {}


    Note(const string& t) : text(t) {}
};

class NoteManager {
private:
    static const int MAX_SIZE = 100;
    Note notes[MAX_SIZE];
    int front;
    int rear;

public:
    NoteManager() : front(0), rear(0) {}

    void addNote(const string& text) {
        if ((rear + 1) % MAX_SIZE == front) {
            cout << "Queue is full. Cannot add more notes." << "\n";
        }
        else {
            notes[rear] = Note(text);
            rear = (rear + 1) % MAX_SIZE;
            cout << "Note added: " << text << "\n";
        }
    }

    void removeNote() {
        if (front == rear) {
            cout << "No notes to remove." << "\n";
        }
        else {
            cout << "Removing note: " << notes[front].text << "\n";
            front = (front + 1) % MAX_SIZE;
        }
    }

    void displayNotes() const {
        if (front == rear) {
            cout << "No notes available." << "\n";
        }
        else {
            cout << "Notes in the queue:" << "\n";
            int i = front;
            while (i != rear) {
                cout << "- " << notes[i].text << "\n";
                i = (i + 1) % MAX_SIZE;
            }
        }
    }
};

int main() {
    NoteManager noteManager;

    noteManager.addNote("Buy groceries");
    noteManager.addNote("Call John");
    noteManager.addNote("Finish project");

    noteManager.displayNotes();

    noteManager.removeNote();

    noteManager.displayNotes();

    return 0;
}