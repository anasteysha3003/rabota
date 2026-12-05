House house1 = new House(1, 50, 2000);
House house2 = new House(2, 30, 2010);
District d1 = new CenterDistrict(house1);
District d2 = new OutskirtsDistrict(house2);
District[] districts = { d1, d2 };
Console.WriteLine($"Текущий год: {DateTime.Now.Year}");
foreach (District d in districts)
{
    Console.WriteLine($"Район: {d.Name}");
    Console.WriteLine($"  Дом {d.House.Number}");
    Console.WriteLine($"  Квартир: {d.House.Flats}");
    Console.WriteLine($"  Год постройки: {d.House.BuildYear}");
    Console.WriteLine($"  Q  = {d.House.Q():F2}");
    Console.WriteLine($"  Qp = {d.Qp():F2}");
}
class House
{
    public int Number; 
    public int Flats;
    public int BuildYear;
    public House(int number, int flats, int buildYear)
    {
        Number = number;
        Flats = flats;
        BuildYear = buildYear;
    }
    public double Q()
    {
        int T = DateTime.Now.Year;
        return Flats + 2.0 * (T - BuildYear);
    }
}
class District
{
    public string Name;
    public House House;

    public District(string name, House house)
    {
        Name = name;
        House = house;
    }
    public virtual double Qp()
    {
        return House.Q();
    }
}
class CenterDistrict:District
{
    public CenterDistrict(House house):base("Центр", house){ }
    public override double Qp()
    {
        return 2 * House.Q();
    }
}
class OutskirtsDistrict:District
{
    public OutskirtsDistrict(House house):base("Окраина", house) { }
    public override double Qp()
    {
        return 0.5 * House.Q();
    }
}