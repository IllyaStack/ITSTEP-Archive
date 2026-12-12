#include <iostream>

using namespace std;

int findMax(const int arr[], int size) {
    if (size <= 0) {
        return 0;
    }

    int maxVal = arr[0];
    for (int i = 1; i < size; ++i) {
        if (arr[i] > maxVal) {
            maxVal = arr[i];
        }
    }

    return maxVal;
}

void addNumbersAroundMax(int arr[], int size, int prefix, int suffix) {
    int maxVal = findMax(arr, size);

    for (int i = 0; i < size; ++i) {
        cout << arr[i] << ' ';
    }
    cout << '\n';

    for (int i = 0; i < size; ++i) {
        if (arr[i] == maxVal) {
            cout << prefix << ' ' << arr[i] << ' ' << suffix << ' ';
        }
        else {
            cout << arr[i] << ' ';
        }
    }
    cout << '\n';
}

int main() {
    int arr[] = { 10, 5, 20, 15, 30 };
    const int size = sizeof(arr) / sizeof(arr[0]);

    addNumbersAroundMax(arr, size, 0, 0);
    //на вкруг найб числа будуть нулі
    return 0;
}