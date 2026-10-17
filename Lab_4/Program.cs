double[] mas1 = new double[9];
double[] mas2 = new double[7];
double[] mas3 = new double[16];
Console.Write("Введите 9 чисел: ");
for (int i = 0; i<mas1.Length; i++)
{
    mas1[i] = double.Parse(Console.ReadLine());
}
Console.Write("Введите 7 чисел: ");
for (int i = 0; i<mas2.Length; i++)
{
    mas2[i] = double.Parse(Console.ReadLine());
}
for (int i = 0; i<mas1.Length; i++)
{
    mas3[i] = mas1[i];
}
int n = 9;
for (int i = 0; i<mas2.Length; i++)
{
    mas3[i] = mas2[i];
    n++;
}
Console.WriteLine($"Третий массив упорядочен по возрастанию: ");
foreach (double m in mas3)
{
    Console.Write(m + " ");
}
Console.WriteLine();