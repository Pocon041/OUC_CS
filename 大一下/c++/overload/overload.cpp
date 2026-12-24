#include<iostream>
#include"square_matrix.h"

//const int size = 4;

int main() {
	int size;
	std::cin >> size;
	square_matrix a(size);
	std::cin >> a;
	std::cout << a << std::endl;
	square_matrix b(size);
	b = a;
	b = b + a;
	std::cout << b << std::endl;
	b = b - a;
	std::cout << b << std::endl;
	return 0;
}