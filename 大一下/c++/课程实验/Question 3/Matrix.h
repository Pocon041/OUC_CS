#include<iostream>

class Matrix
{
public:
	int size;
	int** elements;
	Matrix(int size);
	Matrix operator*(const Matrix& c2);
	friend std::ostream& operator<< (std::ostream& out, const Matrix& a);
	friend std::istream& operator>>(std::istream& in, const Matrix& a);
};