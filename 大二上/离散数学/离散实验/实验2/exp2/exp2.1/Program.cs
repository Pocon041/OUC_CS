using System;
using System.Collections.Generic;
using System.Linq;

class GraphUtilities
{
    // 关联矩阵
    public static List<List<int>> IncidenceMatrix(List<List<int>> adjacencyMatrix)
    {
        var matrix = new List<List<int>>();
        var tempMatrix = adjacencyMatrix.Select(row => row.ToList()).ToList(); // Deep copy

        for (int i = 0; i < adjacencyMatrix.Count; i++)
        {
            for (int j = 0; j < adjacencyMatrix.Count; j++)
            {
                while (tempMatrix[i][j] > 0)
                {
                    var t = new int[adjacencyMatrix.Count];
                    t[i] = 1;
                    t[j] = 1;
                    matrix.Add(t.ToList());

                    tempMatrix[i][j]--;
                    tempMatrix[j][i]--; // Ensure symmetric adjustment
                }
            }
        }
        return matrix;
    }

    // 生成树
    public static (List<List<int>>, List<List<int>>, List<int>) Tree(List<List<int>> incidenceMatrix)
    {
        int nodeCount = incidenceMatrix.Count;
        var combinations = GetCombinations(Enumerable.Range(0, incidenceMatrix.Count), nodeCount - 1);
        List<int> selectedEdges = null;

        foreach (var combo in combinations)
        {
            var subMatrix = combo.Select(index => incidenceMatrix[index].Skip(1).ToList()).ToList();
            if (CalculateDeterminant(subMatrix) != 0)
            {
                selectedEdges = combo.ToList();
                break;
            }
        }

        var adjacencyTree = CreateEmptyMatrix(nodeCount);
        var incidenceTree = selectedEdges.Select(index => incidenceMatrix[index]).ToList();

        foreach (var edge in incidenceTree)
        {
            var connectedNodes = edge.Select((value, index) => (value, index)).Where(e => e.value == 1).Select(e => e.index).ToList();
            adjacencyTree[connectedNodes[0]][connectedNodes[1]] = 1;
            adjacencyTree[connectedNodes[1]][connectedNodes[0]] = 1;
        }

        return (adjacencyTree, incidenceTree, selectedEdges);
    }

    // 生成树的个数
    public static int TreeNumber(List<List<int>> adjacencyMatrix)
    {
        var size = adjacencyMatrix.Count;
        var laplacianMatrix = new List<List<int>>();

        for (int i = 1; i < size; i++)
        {
            var row = new List<int>();
            for (int j = 1; j < size; j++)
            {
                if (i == j)
                {
                    row.Add(adjacencyMatrix[i].Sum());
                }
                else
                {
                    row.Add(-adjacencyMatrix[i][j]);
                }
            }
            laplacianMatrix.Add(row);
        }

        return (int)Math.Round(CalculateDeterminant(laplacianMatrix), 0);
    }

    // Helper functions
    private static List<List<int>> CreateEmptyMatrix(int size)
    {
        var matrix = new List<List<int>>();
        for (int i = 0; i < size; i++)
        {
            matrix.Add(new List<int>(new int[size]));
        }
        return matrix;
    }

    private static IEnumerable<IEnumerable<int>> GetCombinations(IEnumerable<int> list, int length)
    {
        if (length == 0) return new[] { new int[0] };
        return list.SelectMany((e, i) =>
            GetCombinations(list.Skip(i + 1), length - 1).Select(c => (new[] { e }).Concat(c)));
    }

    private static double CalculateDeterminant(List<List<int>> matrix)
    {
        var n = matrix.Count;
        var m = matrix.Select(row => row.Select(v => (double)v).ToArray()).ToArray();
        return Determinant(m);
    }

    private static double Determinant(double[][] matrix)
    {
        int n = matrix.Length;
        var tempMatrix = matrix.Select(row => row.ToArray()).ToArray();
        double det = 1;

        for (int i = 0; i < n; i++)
        {
            if (tempMatrix[i][i] == 0)
            {
                bool swapped = false;
                for (int j = i + 1; j < n; j++)
                {
                    if (tempMatrix[j][i] != 0)
                    {
                        SwapRows(tempMatrix, i, j);
                        det *= -1;
                        swapped = true;
                        break;
                    }
                }
                if (!swapped) return 0;
            }

            det *= tempMatrix[i][i];
            for (int j = i + 1; j < n; j++)
            {
                double factor = tempMatrix[j][i] / tempMatrix[i][i];
                for (int k = i; k < n; k++)
                {
                    tempMatrix[j][k] -= factor * tempMatrix[i][k];
                }
            }
        }
        return det;
    }

    private static void SwapRows(double[][] matrix, int row1, int row2)
    {
        var temp = matrix[row1];
        matrix[row1] = matrix[row2];
        matrix[row2] = temp;
    }
}

class Program
{
    static void Main()
    {
        // 示例：图的邻接矩阵
        var adjacencyMatrix = new List<List<int>>()
        {
            new List<int> { 0, 1, 1, 0 ,1},
            new List<int> { 1, 0, 1, 0 ,1},
            new List<int> { 1, 1, 0, 1 ,0},
            new List<int> { 0, 0, 1, 0, 1},
            new List<int> { 1, 1, 0, 1, 0},
        };

        // 计算关联矩阵
        var incidenceMatrix = GraphUtilities.IncidenceMatrix(adjacencyMatrix);
        Console.WriteLine("关联矩阵:");
        PrintMatrix(incidenceMatrix);

        // 计算生成树
        var (adjTree, incTree, edges) = GraphUtilities.Tree(adjacencyMatrix);
        Console.WriteLine("\n生成树的邻接矩阵:");
        PrintMatrix(adjTree);
        Console.WriteLine("\n生成树的关联矩阵:");
        PrintMatrix(incTree);

        // 计算生成树的个数
        int treeCount = GraphUtilities.TreeNumber(adjacencyMatrix);
        Console.WriteLine("\n生成树的个数: " + treeCount);
    }

    // 打印矩阵的辅助函数
    static void PrintMatrix(List<List<int>> matrix)
    {
        foreach (var row in matrix)
        {
            Console.WriteLine(string.Join(" ", row));
        }
    }
}