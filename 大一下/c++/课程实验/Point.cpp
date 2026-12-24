#include<iostream>
using namespace std;

class Point{
public:
	Point(int X,int Y);
	int getX();
	int getY();
private:
	int X;
	int Y;
};

Point::	Point(int X,int Y){
	this->X=X;
	this->Y=Y;
}

int Point:: getX(){
	return this->X;
}

int Point:: getY(){
	return this->Y;
}

int main(){
	Point a(5,10);
	Point *p=&a;
	int (Point::*fucpointer)()=&Point::getX;   //返回类型 (类名::*指针名)(parameter list) = &类名::成员函数名;;
	//int Point::*ptr;
	//ptr=&Point::X;     私有成员不可以通过这种方式调用
	//cout<<a.*ptr;
	cout<<a.getX()<<endl;  
	cout<<(a.*fucpointer)()<<endl;  //类名.*指针名 (parameter list);
	cout<<(p->*fucpointer)()<<endl; //指向类的指针名 -> *指针名 (parameter list);
}