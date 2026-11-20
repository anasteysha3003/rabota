DateTime start = DateTime.Parse(Console.ReadLine());
Workers[] workers = new Workers[5];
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
    workers[i].date = Console.ReadLine()!;

    Console.WriteLine();
}
for (int i = 0;i < workers.Length; i++)
{
    if () 
    {
        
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