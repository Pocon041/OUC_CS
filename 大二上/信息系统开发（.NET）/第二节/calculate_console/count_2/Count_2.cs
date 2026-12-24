using System;

namespace Count2
{
	class Count_2
	{
		static void Main(string[] args)    
		{
			int a = 1, b = 2, c = 3;
			bool n = ((((c++ + --a) * b) != 2) && true);
			Console.WriteLine("(((c++ + --a) * b) != 2) && true的值为：" + n);
		}
	}
}