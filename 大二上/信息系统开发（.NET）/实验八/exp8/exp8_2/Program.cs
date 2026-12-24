/*
实验2：自定义事件
（1）实验要求：
定义事件发布类课程，在课程类里面定义事件上课OnAttendClass。
定义订阅类学生，当学生开始上课时（调用学生类的BeginClass方法时），绑定"OnAttendClass"事件处理程序，
开始上课（执行事件处理程序）。下课时（调用学生类的FinishClass方法），解除"OnAttendClass"事件处理程序。
同理，定义订阅类教师，实现OnAttendClass事件绑定和解除，以及事件处理程序。
（2）实验分析：
自定义事件步骤参考：
1）声明关于事件的委托；2）定义发布者类，包括事件定义，触发函数; 3) 定义订阅这类，包括事件绑定，事件处理程序; 4）主程序实例化对象，并实现事件的触发和执行。
*/


using System;

namespace exp8_2
{
	class Program
	{
		public delegate void CourseEventHandler(bool onclass);

		class Course
		{
			public bool onClass=false;
			public event CourseEventHandler OnAttendClass;	//声明事件
			public void AttendClass() 
			{
				onClass=!onClass;
				Console.WriteLine(onClass ? "上课了" : "下课了");
				if (OnAttendClass != null)
				{
					OnAttendClass(onClass);		//触发事件
				}
			}
		}
		class Student 
		{
			public bool stuClass = true;
			public void BeginClass(Course course)
			{
				course.OnAttendClass += ClassChange;
			}
            public void FinishClass(Course course)
            {
                course.OnAttendClass -= ClassChange;
            }
            public virtual void ClassChange(bool onClass)
			{
				if (onClass && stuClass)
				{
					stuClass = false;
					Console.WriteLine("学生上课了");
				}
				else if (!onClass && !stuClass)
				{
					stuClass=true;
					Console.WriteLine("学生下课了");
				}
			}
		}


		class Teacher
		{
			public bool teaClass = true;
			public void BeginClass(Course course)
			{
				course.OnAttendClass += ClassChange;
			}
			public void FinishClass(Course course)
			{
				course.OnAttendClass -= ClassChange;
			}
			public virtual void ClassChange(bool onClass)
			{
                if (onClass && teaClass)
                {
                    teaClass = false;
                    Console.WriteLine("老师来讲课了");
                }
                else if (!onClass && !teaClass)
                {
                    teaClass = true;
                    Console.WriteLine("老师回办公室了");
                }
            }
		}


		static void Main(string[] args)
		{
			Course course = new Course();
			Student student = new Student();
			Teacher teacher = new Teacher();
			student.BeginClass(course);
			teacher.BeginClass(course);
			course.AttendClass();
			course.AttendClass();
			teacher.FinishClass(course);
			student.FinishClass(course);
		}
	}
}