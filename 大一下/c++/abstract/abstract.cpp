#include"Shape.h"
#include<iostream>
#include<iomanip>

int main() {
	Circle o(3);
	Square a(1,2);
	Rectangle b(1,2);
	Shape* p[3] = { &o,&a,&b };
	for (int i = 0; i < 3; i++) {
		std::cout << std::fixed<<std::setprecision(2)<< p[i]->area() << std::endl;
		std::cout << std::fixed << std::setprecision(2) << p[i]->perimeter() << std::endl;
	}

}