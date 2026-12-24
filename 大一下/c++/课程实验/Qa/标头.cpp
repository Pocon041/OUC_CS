#include "БъЭЗ.h"
#include <iostream>
using namespace  std;

Person::Person(int age):age(age)
{
	cout << "Person Alice constructed." << endl;
}

Waiter::Waiter(int age, long long int ID):Person(age),ID(ID)
{
	cout << "Waiter Alice constructed." << endl;
}

Singer::Singer(int age, int score) :Person(age), score(score)
{
	cout << "Singer Alice constructed." << endl;
}

SingingWaiter::SingingWaiter(int age, long long int ID, int score, int grade):Singer(age,score),Waiter(age,ID),Person(age),grade(grade)
{
	cout << "SingingWaiter Alice constructed." << endl;
}
