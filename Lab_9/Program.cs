Parallelepiped p = new Parallelepiped();
Console.Write("Введите длину: ");
p.A = double.Parse(Console.ReadLine());
Console.Write("Введите ширину: ");
p.B = double.Parse(Console.ReadLine());
Console.Write("Введите высоту: ");
p.C = double.Parse(Console.ReadLine());
Console.WriteLine("Объём параллелепипеда: " + p.Volume());
Console.WriteLine("Длина наибольшей диагонали: " + p.MaxDiagonal());
class Parallelepiped
{
    private double a;
    private double b;
    private double c;
    public double A
    {
        private get { return a; }
        set { if (value > 0) a = value; }
    }
    public double B
    {
        private get { return b; }
        set { if (value > 0) b = value; }
    }
    public double C
    {
        private get { return c; }
        set { if (value > 0) c = value; }
    }
    public double Volume()
    {
        return A * B * C;
    }
    public double MaxDiagonal()
    {
        return Math.Sqrt(A * A + B * B + C * C);
    }
}