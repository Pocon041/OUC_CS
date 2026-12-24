using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> degreeSequence = new List<int>();
        Console.WriteLine("请输入非负度数列，用空格分隔，按回车键结束：");

        // 读取一行输入
        string input = Console.ReadLine();
        string[] inputs = input.Split(' ');

        foreach (string str in inputs)
        {
            if (int.TryParse(str, out int number))
            {
                degreeSequence.Add(number); // 将有效整数添加到列表
            }
            else
            {
                Console.WriteLine($"'{str}' 不是有效的整数，已跳过。");
            }
        }

        // 判断是否可简单图化并构建邻接矩阵
        if (IsGraphical(degreeSequence, out int[,] adjacencyMatrix))
        {
            Console.WriteLine("该度数序列可以构成简单图，邻接矩阵如下：");
            PrintAdjacencyMatrix(adjacencyMatrix);

            // 判断图是否连通
            bool isConnected = IsConnected(adjacencyMatrix);
            Console.WriteLine($"该图是否连通: {(isConnected ? "是" : "否")}");
        }
        else
        {
            Console.WriteLine("该度数序列不可简单图化。");
        }
    }

    static bool IsGraphical(List<int> degrees, out int[,] adjacencyMatrix)
    {
        int n = degrees.Count;

        // 初步检查：如果有度数大于 n - 1，返回 false
        if (degrees.Exists(d => d > n - 1))
        {
            adjacencyMatrix = null;
            return false;
        }

        int degreeSum = 0;
        foreach (int degree in degrees)
        {
            degreeSum += degree;
        }
        if (degreeSum % 2 == 1)
        {
            adjacencyMatrix = null;
            return false;
        }

        // 初始化邻接矩阵
        adjacencyMatrix = new int[n, n];

        while (true)
        {
            // 找到最大度数的顶点
            int maxDegreeIndex = -1;
            for (int i = 0; i < degrees.Count; i++)
            {
                if (maxDegreeIndex == -1 || degrees[i] > degrees[maxDegreeIndex])
                {
                    maxDegreeIndex = i;
                }
            }

            if (maxDegreeIndex == -1 || degrees[maxDegreeIndex] == 0)
                return true; // 所有度数为 0，完成

            int d1 = degrees[maxDegreeIndex];
            degrees[maxDegreeIndex] = 0; // 当前顶点度数置为 0

            if (d1 > degrees.Count - 1)
            {
                adjacencyMatrix = null;
                return false;
            }

            // 更新其余的度数并构建邻接矩阵
            for (int i = 0; i < d1; i++)
            {
                int targetIndex = (maxDegreeIndex + 1 + i) % degrees.Count;

                // 连边
                adjacencyMatrix[maxDegreeIndex, targetIndex] = 1;

                // 更新度数
                degrees[targetIndex]--;
                if (degrees[targetIndex] < 0)
                {
                    adjacencyMatrix = null;
                    return false;
                }
            }

            // 移除处理完的顶点
            degrees.RemoveAt(maxDegreeIndex);
        }
    }

    static void PrintAdjacencyMatrix(int[,] adjacencyMatrix)
    {
        int n = adjacencyMatrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(adjacencyMatrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    static bool IsConnected(int[,] adjacencyMatrix)
    {
        int n = adjacencyMatrix.GetLength(0);
        bool[] visited = new bool[n];
        DFS(adjacencyMatrix, visited, 0);

        // 检查是否所有顶点都被访问
        for (int i = 0; i < n; i++)
        {
            if (!visited[i])
                return false;
        }
        return true;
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

    static void DFS(int[,] adjacencyMatrix, bool[] visited, int vertex)
    {
        visited[vertex] = true; // 将当前顶点标记为已访问  

        int n = adjacencyMatrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            if (adjacencyMatrix[vertex, i] == 1 && !visited[i])
            {
                DFS(adjacencyMatrix, visited, i); // 递归访问邻接顶点  
            }
        }
    }
}