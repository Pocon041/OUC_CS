using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 示例度数列
        //List<int> degreeSequence = new List<int> { 4, 4, 3, 3, 2, 2 };

        List<int> degreeSequence = new List<int>();
        Console.WriteLine("请输入非负度数列，用空格分隔，按回车键结束：");

        // 读取一行输入
        string input = Console.ReadLine();

        // 将输入字符串按空格分割，并尝试转换为整数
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
        if (HasInvalidDegree(degrees, n))
        {
            adjacencyMatrix = null;
            Console.WriteLine("\n该度数列不可图化");
            return false;
        }

        // 检查度数和是否为偶数
        if (!HasEvenDegreeSum(degrees))
        {
            adjacencyMatrix = null;
            Console.WriteLine("\n该度数列不可图化");
            return false;
        }

        // 初始化邻接矩阵
        adjacencyMatrix = new int[n, n];
        var indexMap = InitializeIndexMap(n);

        // 持续处理直到所有的度数都为 0 或发现负数
        while (true)
        {
            // 按度数从大到小排序，同时保留顶点索引
            SortByDegreeDescending(degrees, indexMap);

            // 移除零度的顶点
            if (degrees[0] == 0) // 如果所有度数为 0，完成
                return true;

            // 取出最大度数
            int d1 = degrees[0];
            degrees[0] = 0; // 当前顶点度数置为 0

            if (d1 > degrees.Count - 1)
            {
                adjacencyMatrix = null;
                return false;
            }

            // 更新其余的度数并构建邻接矩阵
            for (int i = 1; i <= d1; i++)
            {
                int currentIndex = indexMap[0];
                int targetIndex = indexMap[i];

                // 避免重边和自环
                if (adjacencyMatrix[currentIndex, targetIndex] == 1 || currentIndex == targetIndex)
                {
                    adjacencyMatrix = null;
                    return false;
                }

                // 连边
                adjacencyMatrix[currentIndex, targetIndex] = 1;
                adjacencyMatrix[targetIndex, currentIndex] = 1;

                // 更新度数
                degrees[i]--;
                if (degrees[i] < 0)
                {
                    adjacencyMatrix = null;
                    return false;
                }
            }

            // 移除处理完的顶点
            degrees.RemoveAt(0);
            indexMap.RemoveAt(0);
        }
    }

    // 检查是否有度数大于 n - 1 的顶点
    static bool HasInvalidDegree(List<int> degrees, int n)
    {
        foreach (var degree in degrees)
        {
            if (degree > n - 1)
                return true;
        }
        return false;
    }

    // 检查度数和是否为偶数
    static bool HasEvenDegreeSum(List<int> degrees)
    {
        int degreeSum = 0;
        foreach (var degree in degrees)
        {
            degreeSum += degree;
        }
        return degreeSum % 2 == 0;
    }

    // 初始化顶点索引
    static List<int> InitializeIndexMap(int n)
    {
        List<int> indexMap = new List<int>();
        for (int i = 0; i < n; i++)
        {
            indexMap.Add(i);
        }
        return indexMap;
    }

    // 按度数从大到小排序
    static void SortByDegreeDescending(List<int> degrees, List<int> indexMap)
    {
        for (int i = 0; i < degrees.Count - 1; i++)
        {
            for (int j = i + 1; j < degrees.Count; j++)
            {
                if (degrees[i] < degrees[j])
                {
                    // 交换度数
                    int tempDegree = degrees[i];
                    degrees[i] = degrees[j];
                    degrees[j] = tempDegree;

                    // 交换索引
                    int tempIndex = indexMap[i];
                    indexMap[i] = indexMap[j];
                    indexMap[j] = tempIndex;
                }
            }
        }
    }

    // 打印邻接矩阵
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
        int count = 0;

        // 从第一个顶点开始深度优先搜索（DFS）
        DFS(adjacencyMatrix, visited, 0);

        // 统计访问过的顶点数
        foreach (var v in visited)
        {
            if (v)
                count++;
        }

        return count == n; // 若访问的顶点数与总顶点数相等，则图连通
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