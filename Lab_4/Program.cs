//лабораторная работа 4.1
//double[] mas1 = new double[9];
//double[] mas2 = new double[7];
//double[] mas3 = new double[16];
//Console.Write("Введите 9 чисел: ");
//for (int i = 0; i<mas1.Length; i++)
//{
//    mas1[i] = double.Parse(Console.ReadLine());
//}
//Console.Write("Введите 7 чисел: ");
//for (int i = 0; i<mas2.Length; i++)
//{
//    mas2[i] = double.Parse(Console.ReadLine());
//}
//for (int i = 0; i<mas1.Length; i++)
//{
//    mas3[i] = mas1[i];
//}
//int n = 9;
//for (int i = 0; i<mas2.Length; i++)
//{
//    mas3[i] = mas2[i];
//    n++;
//}
//Console.WriteLine($"Третий массив упорядочен по возрастанию: ");
//foreach (double m in mas3)
//{
//    Console.Write(m + " ");
//}
//Console.WriteLine();

//лабораторная работа 4.2
//try
//{
//    Console.Write("Введите размер квадратной матрицы: ");
//    int n = int.Parse(Console.ReadLine());
//    int[,] mas1 = new int[n, n];
//    Random rnd = new Random();
//    for (int i = 0; i < n; i++)
//    {
//        for (int j = 0; j < n; j++)
//        {
//            mas1[i, j] = rnd.Next(0, 20);
//            Console.Write($"{mas1[i, j]} ");
//        }
//        Console.WriteLine();
//    }
//    int m = n * (n - 1) / 2;
//    int[] mas2 = new int[m];
//    int p = 0;
//    for (int i = 0; i < n; i++)
//    {
//        for (int j = 0; j < i; j++)
//        {
//            mas2[p] = mas1[i, j];
//            p++;
//        }
//        Console.WriteLine();
//    }
//    for(int i = 0; i<mas2.Length-1; i++)
//    {
//        for (int j = i+1; j < mas2.Length; j++)
//        {
//            if (mas2[i] > mas2[j])
//            {
//                int temp = mas2[i];
//                mas2[i] = mas2[j];
//                mas2[j] = temp;
//            }
//        }
//    }
//    foreach (int i in mas2) Console.Write($"{i}");
//    Console.WriteLine();
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
Console.WriteLine();