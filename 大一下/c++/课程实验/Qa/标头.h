class Person
{
private:
	int age;
public:
	Person(int age);
};

class Waiter:virtual public Person
{
private:
	long long int ID;
public:
	Waiter(int age, long long int ID);
};

class Singer:virtual public Person
{
private:
	int score;
public:
	Singer(int age,  int score);
};

class SingingWaiter: public Waiter,public Singer
{
private:
	int grade;
public:
	SingingWaiter(int age, long long int ID, int score, int grade);
};