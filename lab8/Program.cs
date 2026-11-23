const int TotalQuestions = 20;
const int MaxErrors = 2;
DateTime[] startTime = new DateTime[3];
DateTime[] endTime = new DateTime[3];
string[] fio = new string[3];
int[] correctAnswers = new int[3];
double[] spentMinutes = new double[3];
for (int i = 0; i < 3; i++)
{
    Console.Write("ФИО: ");
    fio[i] = Console.ReadLine();
    Console.Write("Дата и время начала (гггг-мм-дд чч:мм): ");
    startTime[i] = DateTime.Parse(Console.ReadLine());
    Console.Write("Время окончания (чч:мм): ");
    endTime[i] = startTime[i].Date + TimeSpan.Parse(Console.ReadLine());
    Console.Write("Количество правильных ответов: ");
    correctAnswers[i] = int.Parse(Console.ReadLine());
    spentMinutes[i] = (endTime[i] - startTime[i]).TotalMinutes;
}
int passingScore = TotalQuestions - MaxErrors;
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"{fio[i]}. Дата: {startTime[i]:dd.MM.yyyy}, с {startTime[i]:HH:mm} до {endTime[i]:HH:mm}, время: {spentMinutes[i]:F1} мин, правильных ответов: {correctAnswers[i]} из {TotalQuestions}");
}
DateTime monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
bool found = false;
for (int i = 0; i < 3; i++)
{
    if (startTime[i] >= monthStart.AddMonths(-1) && startTime[i] < monthStart && correctAnswers[i] >= passingScore)
    {
        Console.WriteLine($"{fio[i]}, {startTime[i]:dd.MM.yyyy}, правильных ответов: {correctAnswers[i]}, время: {spentMinutes[i]:F1} мин");
        found = true;
    }
}
if (!found)
{
    Console.WriteLine("Положительных результатов за прошлый месяц нет.");
}