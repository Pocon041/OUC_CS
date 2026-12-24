using System;

namespace exp2
{
	public
	class Program
	{
		static void Main()
		{
			//初始化邻接矩阵
			int[,] matrix = new int[5, 5]
			{
			{ 0, 1, 1,0, 1 },
			{ 1, 0, 1,0, 1 },
			{ 1, 1, 0,1, 0 },
			{ 0, 0, 1,0, 1 },
			{ 1, 1, 0,1, 0 },
			};
			for (int i = 0; i < matrix.GetLength(0); i++)
			{
				for (int j = 0; j < matrix.GetLength(1); j++)
				{
					Console.Write(matrix[i, j] + " ");
				}
				Console.WriteLine();
			}
			Console.WriteLine();

			//得到基本关联矩阵
			//这里默认去掉第一行，利用二进制枚举计算剩下3*3矩阵是否满秩。
			int tree_Count = 0;     //统计生成树的数量
			int[,] basic_matrix = new int[4, 5];        //基本关联矩阵
			for (int i = 1; i < matrix.GetLength(0); i++)
			{
				for (int j = 0; j < matrix.GetLength(1); j++)
				{
					basic_matrix[i - 1, j] = matrix[i, j];
				}
			}
			for (int i = 0; i < basic_matrix.GetLength(0); i++)
			{
				for (int j = 0; j < basic_matrix.GetLength(1); j++)
				{
					Console.Write(basic_matrix[i, j] + " ");
				}
				Console.WriteLine();
			}
			//Console.WriteLine(basic_matrix.GetLength(0));

			//计算生成树的数量

			//生成3*3矩阵
			for (int i = 0; i <= basic_matrix.GetLength(0) - 3; i++)
			{
				for (int j = i + 1; j < basic_matrix.GetLength(0) - 1; j++)
				{
					for (int k = j + 1; j < basic_matrix.GetLength(0); j++)
					{
						int[,] matrix_3 = new int[3, 3];
						
					}
				}
			}
		}
	}
}