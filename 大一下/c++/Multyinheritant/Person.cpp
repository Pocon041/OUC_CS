#include"Person.h"
#include<iostream>

Person::Person(int Nage, char Nsex) {
	age = Nage;
	sex = Nsex;
	std::cout << "call class Person constructor" << std::endl;
}

Employee::Employee(int Nage, char Nsex, long long Nwork_ID) :Person(Nage, Nsex),work_ID(Nwork_ID) {
	std::cout << "call class Employee constructor" << std::endl;
}

Student::Student(int Nage, char Nsex, long long Nschool_ID) : Person(Nage, Nsex) ,school_ID(Nschool_ID){ 
	std::cout << "call class Student constructor" << std::endl;
}

void Student::showStudent() const{
	std::cout << school_ID << std::endl;
}



PGA::PGA(int Nage, char Nsex, long long Nwork_ID, long long Nschool_ID, int Nrating) :Employee(Nage, Nsex, Nwork_ID),Student(Nage, Nsex, Nschool_ID), Person(Nage, Nsex),rating(Nrating) {
	std::cout << "call class PGA constructor" << std::endl;
}