//try
//{
//    Console.Write("Введите переменную n:");
//    int n = int.Parse(Console.ReadLine());
//    int k3 = 0;
//    int klast = 0;
//    int kodd = 0;
//    int sum5 = 0;
//    long mult7 = 0;
//    int k05 = 0;
//    int last = n % 10;
//    while (n != 0)
//    {
//        int temp = n % 10;
//        if (temp == 3) k3++;
//        if (temp == last) klast++;
//        if (temp % 2 == 0) kodd++;
//        if (temp > 5) sum5 += temp;
//        if (temp > 7) mult7 *= temp;
//        if (temp == 0 || temp == 5) k05++;
//        n /= 10;
//    }
//    Console.WriteLine($"Количество 3:{k3}");
//    Console.WriteLine($"Последняя цифра встречается: {klast}");
//    Console.WriteLine($"Колличество четный цифр: {kodd}");
//    Console.WriteLine($"Сумма больше 5: {sum5}");
//    Console.WriteLine($"Произведение его цифр, больших семи: {mult7}");
//    Console.WriteLine($"Встречаются цифры 0 и 5: {k05}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//for (int i = 1; i <= 9; i++)
//{ 
//    for(int j=1; j<=9; j++)
//    {
//        Console.Write($" {i}*{j}={i*j} ");
//    }
//    Console.WriteLine();
//}

//int n = 10;
//for (int i = 1; i<=5; i++)
//{
//    for (int j=1; j<=i; j++)
//    {
//        Console.Write(n+" ");
//    }
//    n += 10;
//    Console.WriteLine();
//}

//Лабораторная работа 3.1
//try
//{
//    int m = 0;
//    int n = 0;
//    do
//    {
//        Console.Write("Введите n: ");
//        n = int.Parse(Console.ReadLine());
//        if (n < 0) Console.WriteLine("Введите положительное число");
//        Console.Write("Введите степень m: ");
//        m = int.Parse(Console.ReadLine());
//    }
//    while (n < 0);
//    double s = 0;
//    for (int i = 1; i <= n; i++)
//    {
//        s += Math.Pow(i, m);
//    }
//    Console.WriteLine($"Сумма: {s}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Лабораторная работа 3.2

//try
//{
//    int k = 0;

//    do
//    {
//        Console.Write("Введите k:");
//        k = int.Parse(Console.ReadLine());
//    }
//    while (k < 0);
//    double s = 1;
//    for (int n = 1; n <= k; n++)
//    {
//        long F = 1;
//        for (int i = 1; i <= 3*n; i++)
//        {
//            F *= i;
//        }
//        s *= (Math.Pow(-1, 2 * n) * (n * n - 9) * (n * n - 9)) / F;
//    }
//    Console.WriteLine($"s={s}");

//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}


//Лабораторная работа 3.3
//Console.Write("Введите x: ");
//double x = double.Parse(Console.ReadLine());
//Console.Write("Введите точность eps: ");
//double eps = double.Parse(Console.ReadLine());
//double sum = 0;
//double term;
//int n = 1; 
//int sign = 1;
//do
//{
//    term = sign * Math.Pow(x, 2 * n + 1) / ((2.0 * n - 1) * (2.0 * n + 1));
//    sum += term;
//    sign = -sign;
//    n++;
//}
//while (Math.Abs(term) >= eps);
//Console.WriteLine($"Сумма ряда: {sum}");

//Лабораторная работа 3.4
double xStart = -Math.PI / 2;
double xEnd = 2 * Math.PI;
Console.Write("Введите шаг: ");
double step = double.Parse(Console.ReadLine());
double x = xStart;
while (x <= xEnd + 0.0001)
{
    double y = 0;
    if (x > 4.5)
    {
        y = 1 + 3 * x;
    }
    else if (x >= 1 && x <= 4.5)
    {
        y = Math.Exp(-2 * x);
    }
    else
    {
        y = Math.Cos(2 * x);
    }
    Console.WriteLine($"{x,8:F3};{y,10:F5}");
    x = x + step;
}