using System;

namespace calculate_console
{
	class Circle_calculate
	{
		static void Main(string[] args)
		{
			Console.WriteLine("请输入圆的半径：");
			double r = Convert.ToDouble(Console.ReadLine());
			double area = r * r * Math.PI;
			double round = 2 * Math.PI * r;
			Console.WriteLine("圆的面积为：" + area);
			Console.WriteLine("圆的周长为：" + round);
		}
	}
}