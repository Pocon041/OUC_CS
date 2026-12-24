#include <iostream>

class square_matrix {
	friend std::ostream& operator<< (std::ostream& out, const square_matrix& a);
	friend std::istream& operator>>(std::istream& in, const square_matrix& a);
public:
	square_matrix(int size);
	square_matrix operator+(const square_matrix &b);
	square_matrix operator-(const square_matrix& b);
	square_matrix operator=(const square_matrix& b);
private:
	int size; 
	int** elements;
};