//лабораторная работа 5.1
//char[] mas = new char[11];
//long p = 1;
//bool hasNumber = false;

//for (int i = 0; i < mas.Length; i++)
//{
//    Console.Write($"Введите символ {i + 1}: ");
//    string input = Console.ReadLine();
//    mas[i] = input[0];

//    if (char.IsDigit(mas[i]) || (mas[i] == '-' && i + 1 < mas.Length && char.IsDigit(mas[i + 1])))
//    {
//        if (char.IsDigit(mas[i]))
//        {
//            p *= (mas[i] - '0');
//            hasNumber = true;
//        }
//        else if (mas[i] == '-')
//        {
//            i++;
//            if (i < mas.Length && char.IsDigit(mas[i]))
//            {
//                p *= (mas[i] - '0');
//                hasNumber = true;
//            }
//        }
//    }
//    if (hasNumber) Console.WriteLine(p);
//    else Console.WriteLine($"Цифр нет");
//}
//базовый вариант 30
//using System.Text.RegularExpressions;

//string pattern = "^[A-Za-z]+$'";
//Console.WriteLine("введите строку");
//string text = Console.ReadLine()!;
//for (int i = 0; i < text.Length; i++)
//{
//    if (!Regex.IsMatch(text[i].ToString(), pattern, RegexOptions.IgnoreCase))
//    {
//        text.Remove(i, 1);
//        i--;
//    }

//}
//Console.WriteLine(text);

//лабораторная работа 5.2
Console.Write("Введите строку: ");
string text = Console.ReadLine();
string result = "";
foreach (char c in text)
{
    result = result + c;
    if (c >= 'А' && c <= 'я')
    {
        result = result + "(" + (int)c + ")";
    }
    else if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
    {
        result = result + "<< >>";
    }
}
Console.WriteLine(result);