#include <iostream>
#include <string>
using namespace std;

void writeToFile(const string& filename, const string& content) {
    FILE* file = fopen(filename.c_str(), "w");
    if (!file) {
        cout << "Error: Could not open file for writing: " << filename << endl;
        return;
    }
    fprintf(file, "%s", content.c_str());
    fclose(file);
}

string readFromFile(const string& filename) {
    string content;
    FILE* file = fopen(filename.c_str(), "r");
    if (!file) {
        cout << "Error: Could not open file for reading: " << filename << endl;
        return content;
    }
    char buffer[256];
    while (fgets(buffer, sizeof(buffer), file) != nullptr) {
        content += buffer;
    }
    fclose(file);
    return content;
}

int main() {
    const string filename = "example.txt";
    const string contentToWrite = "Hello, file handling in C++!";
    writeToFile(filename, contentToWrite);
    string contentRead = readFromFile(filename);
    cout << "Content read from file: " << contentRead << endl;
    return 0;
}