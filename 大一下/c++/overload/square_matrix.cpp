#include<iostream>
#include<iomanip>
#include "square_matrix.h"

square_matrix::square_matrix(int size) :size(size) {
	elements = new int* [size];
	for (int i = 0; i < size; i++) {
		elements[i] = new int[size];
		for (int j = 0; j < size; j++) {
			elements[i][j] = 0;
		}
	}
}

square_matrix square_matrix::operator+(const square_matrix& b){
	square_matrix temp = *this;
	for (int i = 0; i < size; i++) {
		for (int j = 0; j < size; j++) {
			temp.elements[i][j] = this->elements[i][j] + b.elements[i][j];
		}
	}
	return temp;
}

square_matrix square_matrix::operator-(const square_matrix& b){
	square_matrix temp = *this;
	for (int i = 0; i < size; i++) {
		for (int j = 0; j < size; j++) {
			temp.elements[i][j] = this->elements[i][j] - b.elements[i][j];
		}
	}
	return temp;
}

square_matrix square_matrix::operator=(const square_matrix& b){
	for (int i = 0; i < size; i++) {
		for (int j = 0; j < size; j++) {
			this->elements[i][j]=b.elements[i][j];
		}
	}
	return *this;
}

std::ostream& operator<<(std::ostream& out, const square_matrix& a){
	for (int i = 0; i < a.size; i++) {
		std::cout << std::endl;
		for (int j = 0; j < a.size; j++) {
			out <<std::setw(3)<< a.elements[i][j];
		}
	}
	return out;
}

std::istream& operator>>(std::istream& in, const square_matrix& a){
	for (int i = 0; i < a.size; i++) {
		for (int j = 0; j < a.size; j++) {
			in >> a.elements[i][j];
		}
	}
	return in;
}