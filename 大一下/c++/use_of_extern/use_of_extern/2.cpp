#include<iostream>
using namespace std;

int sum(int Date[], int num);

int main() {
	int date[] = { 0,1,2,3,4,5,6,7,8,9 };
	int num = sizeof(date) / sizeof(date[0]);
	cout << "date[0]=" << sizeof(date[0]) << endl;
	cout << "sum=" << sum(date, num) << endl;
	cout << "date=" << sizeof(date) << endl;
}

int sum(int Date[], int num) {
	cout << "Date=" << sizeof(Date) << endl;
	int sum = 0;
	for (int i = 0; i < num; i++)
		sum += Date[i];
	return sum;
}