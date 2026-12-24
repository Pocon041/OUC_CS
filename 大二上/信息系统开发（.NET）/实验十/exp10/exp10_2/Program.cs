using System;
using System.Numerics;

namespace FactorialProgram
{
	class Program
	{
		public static BigInteger Factorial(int n)
		{
			if (n < 0)
			{
				throw new ArgumentException("阶乘只能计算非负整数。");
			}

			BigInteger result = 1;
			for (int i = 1; i <= n; i++)
			{
				result *= i;
				if (result > int.MaxValue)
				{
					throw new OverflowException($"计算的阶乘结果 {n}! 超出数据范围。");
				}
			}
			return result;
		}

		public static void Main(string[] args)
		{
			try
			{
				Console.Write("请输入一个非负整数：");
				string input = Console.ReadLine();

				if (!int.TryParse(input, out int number) || number < 0)
				{
					throw new Exception("输入无效，请输入一个非负整数。");
				}
				else
				{
					BigInteger result = Factorial(number);
					Console.WriteLine($"{number}! = {result}");
				}
			}
			catch (ArgumentException ex)
			{
				Console.WriteLine($"错误: {ex.Message}");
			}
			catch (OverflowException ex)
			{
				Console.WriteLine($"错误: {ex.Message}");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"{ex.Message}");
			}
		}
	}
}