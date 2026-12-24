/*
实验1：委托的用法 
实验要求：
1） 实现委托 printString 可用于引用带有一个字符串作为输入的方法，不返回参数。
2）实现方法打印到控制台 public void WriteToScreen(string str) 及方法打印到文件 public void WriteToFile(string s)
3）使用委托的多路广播方法，将方法WriteToScreen及WriteToFile加载到委托，并进行主程序调用。
*/
using System;
using System.IO;


namespace exp8_2
{
	public delegate void printString(string str);

	class Program {
		static void Main(string[] args)
		{
			static void WriteToScreen(string str)
			{
				Console.WriteLine(str);
			}

			static void WriteToFile(string str)
			{
				File.WriteAllText("example.txt", str);
			}

			string str = "让你飞起来";
			printString print1 = new printString(WriteToScreen);
			print1 += WriteToFile;

			print1(str);
		}
	}
}
