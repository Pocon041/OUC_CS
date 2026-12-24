#include<cmath>

const double pi = 3.1415926;

class Shape {
public:
	virtual double area()=0;
	virtual double perimeter()=0;
};

class Circle :public Shape {
public:
	Circle(double r);
	double area();
	double perimeter();
private:
	double r;
};

class Square :public Shape {
public:
	Square(double a, double b);
	double area();
	double perimeter();
private:
	double a;
	double b;
};

class Rectangle :public Shape {
public:
	Rectangle(double s, double h);
	double area();
	double perimeter();
private:
	double s;
	double h;
};