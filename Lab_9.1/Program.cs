MassaParallelepiped p = new MassaParallelepiped();
Console.Write("Введите длину: ");
p.A = double.Parse(Console.ReadLine());
Console.Write("Введите ширину: ");
p.B = double.Parse(Console.ReadLine());
Console.Write("Введите высоту: ");
p.C = double.Parse(Console.ReadLine());
Console.Write("Введите удельный вес (кг/м3): ");
p.Density = double.Parse(Console.ReadLine());
Console.WriteLine($"Вес бруска: {p.Weight:F2} кг");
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
    public double Volume
    {
        get { return a * b * c; }
    }
}
class MassaParallelepiped: Parallelepiped
{
    private double density;
    public double Density
    {
        get { return density; }
        set { if (value > 0) density = value; }
    }
    public double Weight
    {
        get { return Volume * density; }
    }
}