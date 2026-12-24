#include<fstream>
#include<iostream>
#include<algorithm>
using namespace std;

int main() {
	ofstream file1("first.dat");
	ofstream file2("second.dat");
	int a[10] = { 10,9,8,7,6,5,4,3,2,1 };
	for (int i = 0; i < 5; i++) {
		file1 << a[i]<<" ";
		file2 << a[i + 5]<<" ";
	}	
	file1.close();
	file2.close();

	ifstream file2i("second.dat");
	int second[5] = { 0 };
	for (int i = 0; i < 5; i++) {
		file2i >> second[i];
	}
	file2i.close();
	file1.open("first.dat", ios_base::app);
	for (int i = 0; i < 5; i++) {
		file1 << second[i]<<" ";
	}
	file1.close();

	ifstream file1i("first.dat");
	int b[10] = { 0 };
	for (int i = 0; i < 10; i++) {
		file1i >> b[i];
	}
	sort(b,b+10);
	file2.open("second.dat",ios_base::trunc);
	for(int i=0;i<10;i++){
		file2 << b[i] << " ";
	}
	cout << "OK" << endl;
	return 0;
}