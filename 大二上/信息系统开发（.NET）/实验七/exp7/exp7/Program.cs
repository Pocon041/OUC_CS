using System;

namespace exp7
{
    interface AttendClass
    {
        void attend();
    }

    interface Exam
    {
        void exam();
    }
    public class Person
    {
        public virtual void showName() { Console.Write("我是人\n"); }
    }
    public class Student:Person,AttendClass,Exam    
    {
        public override void showName()
        {
            Console.WriteLine("我是学生");
        }
        public void attend()
        {
            Console.WriteLine("学生来上课了");
        }
        public void exam() 
        {
            Console.WriteLine("学生来参加考试了");
        }
    }

    public class Teacher:Person,AttendClass,Exam
    {
        public override void showName()
        {
            Console.WriteLine("我是老师");
        }
        public void attend()
        {
            Console.WriteLine("老师来上课了");
        }
        public void exam()
        {
            Console.WriteLine("老师来监考了");
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            //student.showName();
            

            Teacher teacher = new Teacher();
            //teacher.showName();

            Exam[] exams = { student, teacher };
            exams[0].exam();
            exams[1].exam();

            AttendClass stuAttend = student;
            AttendClass teacherAttend = teacher;
            stuAttend.attend();
            teacherAttend.attend();
        }
    }
}
