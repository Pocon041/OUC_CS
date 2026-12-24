using System;

class Program
{
    static void Main()
    {
        // 假设一个邻接矩阵，表示一个有向图
        int[,] adjacencyMatrix = {
            { 0, 1, 0, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 0, 1 },
            { 1, 0, 0, 0 }
        };

        int n = adjacencyMatrix.GetLength(0);

        if (IsConnected(adjacencyMatrix, n))
        {
            Console.WriteLine("图是连通的");
        }
        else
        {
            Console.WriteLine("图不是连通的");
        }
    }

    // 判断图是否连通
    static bool IsConnected(int[,] matrix, int n)
    {
        bool[] visited = new bool[n];

        // 从第一个节点开始DFS
        DFS(matrix, 0, visited);

        // 检查所有节点是否都被访问过
        for (int i = 0; i < n; i++)
        {
            if (!visited[i])
            {
                return false;  // 如果有节点没有被访问到，说明图不是连通的
            }
        }

        return true;  // 如果所有节点都被访问到，说明图是连通的
    }

    // 深度优先搜索
    static void DFS(int[,] matrix, int node, bool[] visited)
    {
        visited[node] = true;

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            if (matrix[node, i] == 1 && !visited[i])
            {
                DFS(matrix, i, visited);
            }
        }
    }
}