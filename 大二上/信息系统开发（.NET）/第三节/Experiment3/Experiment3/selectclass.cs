using System;

namespace SelectClass
{
	class Program
	{
		public static void SelectClass()
		{

		}
		static void Main() 
		{
			Console.WriteLine("请输入你的学号：");
			long id = Convert.ToInt64(Console.ReadLine());
			Console.WriteLine("请输入你的姓名：");
			string name = Console.ReadLine();

			//Console.WriteLine(id);
			//Console.WriteLine(name);

			List<string> courses = new List<string>();
			List<string> selectedcourses = new List<string>();

			Console.WriteLine("请选择你的学历");
			Console.WriteLine("1.本科\t2.硕士\t3.博士");
			int choiceDegree = Convert.ToInt32(Console.ReadLine());
			Console.Clear();

			switch (choiceDegree) 
			{
				case 1:
					courses.Add("信息系统开发.NET");
					courses.Add("面向对象的程序设计");
					courses.Add("计算机系统基础");
					break ;
				case 2:
					courses.Add("计算机网络");
					courses.Add("人工智能先导实践");
					courses.Add("计算机操作系统");
					break;
				case 3:
					courses.Add("计算机视觉应用");
					courses.Add("神经网络系统");
					courses.Add("数据库应用");
					break;
				default:
					Console.WriteLine("选择无效");
					return;
			}
			
			while (true)
			{
                Console.WriteLine("可选课程列表:");
                for (int i = 0; i < courses.Count; i++)
                {
                    Console.WriteLine($"{i + 1}: {courses[i]}");
                }

                Console.WriteLine("请输入要选修的课程（输入0退出）");
				int choiceCourse;
				if (int.TryParse(Console.ReadLine(), out choiceCourse))
				{
					if (choiceCourse == 0) { break; }
					else if (choiceCourse > 0 && choiceCourse <= courses.Count) 
					{ 
						string selectedCourse=courses[choiceCourse-1];
                        selectedcourses.Add(selectedCourse);
						Console.WriteLine("已添加课程：" +selectedCourse);
						courses.Remove(selectedCourse);
					}
					else
					{
						Console.WriteLine("输入的数字无效");
					}
				}
			}

			Console.Clear();

			string degree = "0";
			if (choiceDegree == 1){degree = "本科";}
			else if (choiceDegree == 2) { degree = "硕士"; }
			else if(choiceDegree == 3) { degree = "博士"; }
            Console.WriteLine("学生基本信息:");
            Console.WriteLine($"学号: {id}");
            Console.WriteLine($"姓名: {name}");
			Console.WriteLine($"学历：{degree}");
            Console.WriteLine("已选修课程:");
            if (selectedcourses.Count > 0)
            {
                foreach (var course in selectedcourses)
                {
                    Console.WriteLine(course);
                }
            }
            else
            {
                Console.WriteLine("没有选择任何课程。");
            }

        }
	}
}