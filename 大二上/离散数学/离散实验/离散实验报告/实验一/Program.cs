using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
	//程序入口
	static void Main()
	{
		List<int> degrees = new List<int>();
		Console.WriteLine("请输入非负度数列，用空格分隔，按回车键结束：");

		string input = Console.ReadLine();

		if (input == null) 
		{
			return;
		}
		//按照空格分开输入部分
		string[] inputs = input.Split(' ');

		foreach (string str in inputs)
		{
			if (int.TryParse(str, out int number))
			{
				if (number < 0) 
				{
					Console.WriteLine("请输入非负整数");
					return; 
				}
				degrees.Add(number);  
			}
			else
			{
				Console.WriteLine($"'{str}' 不是有效的整数，已跳过。");
			}
		}
		//判断图是否连通
		if (IsGraphical(degrees, out int[,] adjMatrix))
		{
			Console.WriteLine("该度数序列可以构成简单图，邻接矩阵如下：");
			PrintadjMatrix(adjMatrix);

			bool isConnected = IsConnected(adjMatrix);
			Console.WriteLine($"该图是否连通: {(isConnected ? "是" : "否")}");
		}
		else
		{
			Console.WriteLine("该度数序列不可简单图化。");
		}
	}


	//判断是否可图画
	static bool IsGraphical(List<int> degrees, out int[,] adjMatrix)
	{
		int n = degrees.Count;

		//初步检查是否有度数大于 n - 1
		foreach (int d in degrees)
		{
			if (d > n - 1)
			{
				adjMatrix = null;
				Console.WriteLine("\n该度数列不可图化");
				return false;
			}
		}

		//检查度数和是否为偶数
		int degreeSum = 0;
		foreach (int degree in degrees)
		{
			degreeSum += degree;
		}
		if (degreeSum % 2 != 0)
		{
			adjMatrix = null;
			Console.WriteLine("\n该度数列不可图化");
			return false;
		}


		// 初始化
		adjMatrix = new int[n, n];
		int[] indexMap = new int[n];
		for (int i = 0; i < n; i++)
		{
			indexMap[i] = i;
		}

		while (true)
		{
			//进行排序
			for (int i = 0; i < degrees.Count - 1; i++)
			{
				for (int j = 0; j < degrees.Count - 1 - i; j++)
				{
					//对节点和索引同时排序
					if (degrees[j] < degrees[j + 1])
					{
						int temp = degrees[j];
						degrees[j] = degrees[j + 1];
						degrees[j + 1] = temp;

						temp = indexMap[j];
						indexMap[j] = indexMap[j + 1];
						indexMap[j + 1] = temp;
					}
				}
			}

			//如果所有度数为0，返回 true
			if (degrees[0] == 0)
			{
				return true;
			}

			//取出最大度数
			int d1 = degrees[0];
			degrees[0] = 0; 

			if (d1 > degrees.Count - 1)
			{
				adjMatrix = null;
				Console.WriteLine("\n该度数列不可图化");
				return false;
			}

			//连边并更新度数
			for (int i = 1; i <= d1; i++)
			{
				int currentIndex = indexMap[0];
				int targetIndex = indexMap[i];

				//连边
				adjMatrix[currentIndex, targetIndex] = 1;
                adjMatrix[targetIndex, currentIndex] = 1;

                //更新目标顶点的度数
                degrees[i]--;
				if (degrees[i] < 0)
				{
					adjMatrix = null;
					Console.WriteLine("\n该度数列不可图化");
					return false;
				}
			}

			//删除已处理顶点
			degrees.RemoveAt(0);
			for (int i = 1; i < n; i++)
			{
				//同时更新索引
				indexMap[i - 1] = indexMap[i];
			}
		}
	}

	//打印相邻矩阵
	static void PrintadjMatrix(int[,] adjMatrix)
	{
		int n = adjMatrix.GetLength(0);
		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				Console.Write(adjMatrix[i, j] + " ");
			}
			Console.WriteLine();
		}
	}

	//利用dfs判断是否连通
	static bool IsConnected(int[,] adjMatrix)
	{
		int n = adjMatrix.GetLength(0);
		bool[] visited = new bool[n];
		int count = 0;

		DFS(adjMatrix, visited, 0);

		for (int i = 0; i < n; i++)
		{
			if (visited[i])
				count++;
		}
		return count == n;	//如果所有点都能访问到，则这个是连通图
	}

	//dfs遍历图
	static void DFS(int[,] adjMatrix, bool[] visited, int v)
	{
		//储存点是否已访问
		visited[v] = true;

		int n = adjMatrix.GetLength(0);
		for (int i = 0; i < n; i++)
		{
			if (adjMatrix[v, i] == 1 && !visited[i])
			{
				DFS(adjMatrix, visited, i); 
			}
		}
	}
}

/*
 
4 4 3 3 2 2

2 2 2 2 2 2 2 

*/