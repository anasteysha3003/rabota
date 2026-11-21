DateTime end = DateTime.Now;
Workers[] workers = new Workers[3];
for (int i = 0; i < workers.Length; i++)
{
    Console.Write("Введите фио полностью через enter:");
    workers[i].surname = Console.ReadLine()!;
    workers[i].name = Console.ReadLine()!;
    workers[i].patronymic = Console.ReadLine()!;
    Console.Write("Введите должность: ");
    workers[i].post = Console.ReadLine()!;
    Console.Write("Введите пол:");
    workers[i].floor = Console.ReadLine()!;
    Console.Write("Введите дату приема на работу:");
    workers[i].date = DateTime.Parse(Console.ReadLine()!);
    Console.WriteLine();
}
for (int i = 0;i < workers.Length; i++)
{
    TimeSpan days= end - workers[i].date;
    if (days.Days >= 3650) 
    {
        Console.WriteLine($"{workers[i].surname} {workers[i].name} {workers[i].patronymic} {workers[i].post} {workers[i].floor} — стаж больше 10 лет!");
    }
}
struct Workers
{
    public string surname;
    public string name;
    public string patronymic;
    public string post;
    public string floor;
    public DateTime date;
}