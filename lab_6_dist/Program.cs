using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк m: ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите количество столбцов n: ");
        int n = int.Parse(Console.ReadLine());
        double[,] A = new double[m, n];
        Console.WriteLine("Введите элементы матрицы:"); 
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"A[{i},{j}] = ");
                A[i, j] = double.Parse(Console.ReadLine());
            }
        }
        double[] rowSums = new double[m];
        for (int i = 0; i < m; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
            {
                sum += Math.Abs(A[i, j]);
            }
            rowSums[i] = sum;
        }
        double normInfinity = rowSums[0];
        for (int i = 1; i < m; i++)
        {
            if (rowSums[i] > normInfinity)
            { 
                normInfinity = rowSums[i]; 
            }
        }
        double[] colSums = new double[n];
        for (int j = 0; j < n; j++)
        {
            double sum = 0;
            for (int i = 0; i < m; i++)
            {
                sum += Math.Abs(A[i, j]);
            }
            colSums[j] = sum;
        }
        double normOne = colSums[0];
        for (int j = 1; j < n; j++)
        {
            if (colSums[j] > normOne)
            {
                normOne = colSums[j];
            }
        }
        Console.WriteLine($"||A||_∞ = {normInfinity}");
        Console.WriteLine($"||A||_1 = {normOne}");
    }
}