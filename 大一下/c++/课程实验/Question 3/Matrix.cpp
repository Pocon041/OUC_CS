#include<iostream>
#include"Matrix.h"
#include <iomanip>

Matrix::Matrix(int size) :size(size)
{
	elements = new int* [size];
	for (int i = 0; i < size; i++) 
	{
		elements[i] = new int[size];
		for (int j = 0; j < size; j++)
		{
			elements[i][j] = 0;
		}
	}
}

Matrix Matrix::operator*(const Matrix& c2)
{
	Matrix a(size);
	for(int i=0;i<size;i++)
	{
		for(int j=0;j<size;j++)
		{
			a.elements[i][j]=0;
			for(int k=0;k<size;k++)
			{
				a.elements[i][j] += this->elements[i][k] * c2.elements[k][j];
			}
		}
	}
	return a;
}


std::istream& operator>>(std::istream& in, const Matrix& a) {
	for (int i = 0; i < a.size; i++) {
		for (int j = 0; j < a.size; j++) {
			in >> a.elements[i][j];
		}
	}
	return in;
}

std::ostream& operator<<(std::ostream& out, const Matrix& a) {
	for (int i = 0; i < a.size; i++) {
		std::cout << std::endl;
		for (int j = 0; j < a.size; j++) {
			out << std::setw(3) << a.elements[i][j];
		}
	}
	return out;
}