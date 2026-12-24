class Person {
public:
	Person(int Nage, char Nsex);
	void getage(int Nage) { age = Nage; }
	void getsex(char Nsex) { sex = Nsex; }
private:
	int age; 
	char sex;
};

class Student :virtual public Person {
public:
	Student(int Nage, char Nsex, long long  Nschool_ID);
	void getschID(long long Nschool_ID) { school_ID = Nschool_ID; }
	void showStudent() const;
private:
	long long school_ID;
};

class Employee :virtual public Person {
public:
	Employee(int Nage, char Nsex, long long Nwork_ID);
private:
	long long  work_ID;
};

class PGA : public /*Student, Employee*/ Employee,public Student {
public:
	PGA(int Nage, char Nsex, long long Nwork_ID, long long Nschool_ID, int rating);
private:
	int rating;
};