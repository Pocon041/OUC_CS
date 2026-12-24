using System;
using System.Collections.Generic;

class Program
{
	static void Main()
	{
		List<int> degrees = new List<int>();
		Console.WriteLine("请输入多个整数，用空格分隔，按回车键结束：");

		// 读取一行输入  
		string input = Console.ReadLine();

		// 将输入字符串按空格分割，并尝试转换为整数  
		string[] inputs = input.Split(' ');

		foreach (string str in inputs)
		{
			if (int.TryParse(str, out int number))
			{
                degrees.Add(number); // 将有效整数添加到列表  
			}
			else
			{
				Console.WriteLine($"'{str}' 不是有效的整数，已跳过。");
			}
		}

		//输出输入的整数列表
		Console.WriteLine("\n您输入的整数为：");
		foreach (int number in degrees)
		{
			Console.Write(number);
			Console.Write(" ");
		}
		Console.WriteLine();
		if (IsGraphical(degrees))
		{
			if (IsSimpleGraphical(degrees))
			{
				GenerateGraph(degrees, out int[,] adjMatrix);
			}
		}
	}


	public static bool IsGraphical(List<int> degrees)
	{
		int sum_degree = 0;
		foreach (int number in degrees)
		{
			if (number >= degrees.Count)
			{
				Console.WriteLine("\n该度数列不可图化");
				return false;
			}
			sum_degree += number;
		}
		if (sum_degree % 2 == 1) 
		{
			Console.WriteLine("\n该度数列不可图化");
			return false;
		}
		return true;
	}
	public static bool IsSimpleGraphical(List<int> degrees)
	{
		List<int> numbers = new List<int>(degrees);
		while (numbers.Count != 1)
		{
			//Console.WriteLine();
			//输出倒序数组
			Console.WriteLine("\n排序后的结果为：");
            numbers.Sort();
            numbers.Reverse();
			foreach (int number in numbers)
			{
				Console.Write(number);
				Console.Write(" ");
			}

			// 根据条件计算 symbol  
			int symbol = Math.Min(numbers.Count-1, numbers[0]);

			for (int i = 0; i <= symbol; i++)
			{
                numbers[i] -= 1; // 将前 symbol 个数减去 1  
			}

            numbers.RemoveAt(0);

			// 输出变更后的数字  
			Console.WriteLine("\n变更后的数字：");
			foreach (int number in numbers)
			{
				Console.Write(number + " ");
			}
		}
		if (numbers[0] < 0)
		{
			Console.WriteLine("\n该非负整数列不可简单图化");
            return false;
        }
		Console.WriteLine("\n该非负整数列可简单图化");
        return true;
    }

    static bool GenerateGraph(List<int> degrees, out int[,] adjMatrix)
    {
        int n = degrees.Count;

        // 初步检查是否有度数大于 n - 1
        foreach (int d in degrees)
        {
            if (d > n - 1)
            {
                adjMatrix = null;
                Console.WriteLine("\n该度数列不可图化");
                return false;
            }
        }

        // 检查度数和是否为偶数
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

        // 初始化邻接矩阵
        adjMatrix = new int[n, n];
        int[] indexMap = new int[n];
        for (int i = 0; i < n; i++)
        {
            indexMap[i] = i;
        }

        while (true)
        {
            // 对度数和索引一起排序
            for (int i = 0; i < degrees.Count - 1; i++)
            {
                for (int j = 0; j < degrees.Count - 1 - i; j++)
                {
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

            // 如果所有度数为 0，返回 true
            if (degrees[0] == 0)
            {
                return true;
            }

            // 取出最大度数
            int d1 = degrees[0];
            degrees[0] = 0; // 当前顶点度数置为 0

            if (d1 > degrees.Count - 1)
            {
                adjMatrix = null;
                Console.WriteLine("\n该度数列不可图化");
                return false;
            }

            // 连边并更新度数
            for (int i = 1; i <= d1; i++)
            {
                int currentIndex = indexMap[0];
                int targetIndex = indexMap[i];

                // 连边
                adjMatrix[currentIndex, targetIndex] = 1;

                // 更新目标顶点的度数
                degrees[i]--;
                if (degrees[i] < 0)
                {
                    adjMatrix = null;
                    Console.WriteLine("\n该度数列不可图化");
                    return false;
                }
            }

            // 删除已处理顶点
            degrees.RemoveAt(0);
            for (int i = 1; i < n; i++)
            {
                indexMap[i - 1] = indexMap[i];
            }
        }
    }

    public static void PrintAdjMatrix(int[,] matrix)
    {
		Console.WriteLine("\n\n邻接矩阵为：");
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}