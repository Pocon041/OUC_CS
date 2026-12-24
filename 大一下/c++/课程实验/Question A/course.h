class Course
{
public:
	virtual void select() ;
};

class Art: public Course
{
public:
	void select();
};

class Science : public Course
{
public:
	void select();
};

void selectCourse(Course* p)
{
	p->select();
}