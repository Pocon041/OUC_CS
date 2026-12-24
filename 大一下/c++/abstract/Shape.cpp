#include "Shape.h"

Circle::Circle(double r)
{
	this->r = r;
}

double Circle::area(){
	return pi*this->r*this->r;
}

double Circle::perimeter()
{
	return 2*pi*this->r;
}

Square::Square(double a, double b)
{
	this->a = a;
	this->b = b;
}

double Square::area()
{
	return this->a*this->b;
}

double Square::perimeter()
{
	return 2 * (this->a + this->b);
}

Rectangle::Rectangle(double s, double h)
{
	this->h = h;
	this->s = s;
}

double Rectangle::area()
{
	return this->s*this->h/2;
}

double Rectangle::perimeter()
{
	return this->s+this->h+sqrt(this->s*this->s+this->h*this->h);
}


