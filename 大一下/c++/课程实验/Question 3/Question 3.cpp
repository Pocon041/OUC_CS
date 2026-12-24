#include"Matrix.h"
#include<iostream>
#include<fstream>
using namespace  std;

const int size = 2;

int main()
{
	Matrix a(2);
	Matrix b(2);
	ifstream filein("init.dat");
	filein >> a >> b;
	cout << a;
	cout << b;
	ofstream file("put.dat");
	file << a * b;
}