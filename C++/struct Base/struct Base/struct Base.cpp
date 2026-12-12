#include <iostream>

using namespace std;

struct Base {
	float distance[9] = { 0.0f };
};

int main()
{
	Base* book = nullptr;
	int size = 0;
	Base* temp = new Base[size + 1];
	for (int i = 0; i < size; i++)
		temp[i] = book[i];
	delete[] book;
	book = temp;
	for (int i = 0; i < 9; i++)
	{
		book->distance[i] = 0;
	}
	for (int i = 0; i < 9; i++)
	{
		cout << book->distance[i];
	}
}
