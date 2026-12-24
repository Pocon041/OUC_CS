#include"Person.h"

class Student :virtual public Person {
public:
	Student(int Nage, char Nsex, long long  Nschool_ID);
	void getschID(long long Nschool_ID) { school_ID = Nschool_ID; }
private:
	long long school_ID;
};