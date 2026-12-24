using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("请输入多个整数，用空格分隔，按回车键结束：");

        // 读取一行输入
        string input = Console.ReadLine();

        // 将输入字符串按空格分割，并尝试转换为整数
        string[] inputs = input.Split(' ');
        foreach (string str in inputs)
        {
            if (int.TryParse(str, out int number))
            {
                numbers.Add(number); // 将有效整数添加到列表
            }
            else
            {
                Console.WriteLine($"'{str}' 不是有效的整数，已跳过。");
            }
        }
        if (numbers.Count == 0) { return; }

        // 输出输入的整数列表
        Console.WriteLine("\n您输入的整数为：");
        numbers.Sort();
        numbers.Reverse();
        foreach (int number in numbers)
        {
            Console.Write(number);
            Console.Write(" ");
        }
        Console.WriteLine();

        if (IsGraphical(numbers))
        {
            GenerateAndPrintGraph(numbers);
        }
    }

    public static bool IsGraphical(List<int> numbers)
    {
        int sumDegree = 0;
        foreach (int number in numbers)
        {
            if (number >= numbers.Count)
            {
                Console.WriteLine("\n该度数列不可图化");
                return false;
            }
            sumDegree += number;
        }
        if (sumDegree % 2 == 1)
        {
            Console.WriteLine("\n该度数列不可图化");
            return false;
        }
        return true;
    }

    public static void GenerateAndPrintGraph(List<int> degrees)
    {
        // 克隆度数列表以防修改原数据
        List<int> numbers = new List<int>(degrees);
        int n = numbers.Count;

        // 初始化邻接矩阵
        int[,] adjMatrix = new int[n, n];

        while (true)
        {
            // 排序和倒序
            numbers.Sort();
            numbers.Reverse();

            // 如果所有度数为0，则完成图的构建
            if (numbers[0] == 0)
            {
                Console.WriteLine("\n该非负整数列可简单图化，邻接矩阵为：");
                PrintAdjMatrix(adjMatrix);
                return;
            }

            // 取出当前最大度数
            int maxDegree = numbers[0];
            numbers.RemoveAt(0); // 移除最大度数

            if (maxDegree > numbers.Count)
            {
                Console.WriteLine("\n该非负整数列不可简单图化");
                return;
            }

            // 为最大度数的顶点分配边
            for (int i = 0; i < maxDegree; i++)
            {
                numbers[i] -= 1; // 将对应顶点的度数减1
                adjMatrix[degrees.Count - numbers.Count - 1, degrees.Count - numbers.Count + i] = 1;
                adjMatrix[degrees.Count - numbers.Count + i, degrees.Count - numbers.Count - 1] = 1;
            }

            // 检查是否出现负度数
            if (numbers.Exists(x => x < 0))
            {
                Console.WriteLine("\n该非负整数列不可简单图化");
                return;
            }
        }
    }

    public static void PrintAdjMatrix(int[,] matrix)
    {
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