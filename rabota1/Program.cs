//Console.Write("Введите ваше имя:");
//string name = Console.ReadLine();
//Console.WriteLine("Меня зовут" + name);
//Console.WriteLine("Меня зовут {0} ",name);
//Console.WriteLine($"Меня зовут {name}");

//Console.Write("Введите х:");
//int x = int.Parse(Console.ReadLine());
//Console.Write("Введите у:");
//int y = int.Parse(Console.ReadLine());
//int s = y + x;
//Console.WriteLine($"{x}+{y}={s}");

//Console.Write("Введите угол в градусах:");
//double angle = double.Parse(Console.ReadLine());
//double y = Math.Sin(angle*Math.PI/180);
//Console.WriteLine($"y={y:F2}");

//Console.Write("Введите степень числа:");
//double number = double.Parse(Console.ReadLine());
//double y = Math.Exp(7*number);
//Console.WriteLine($"y={y:f2}");

//Console.WriteLine($"{Math.PI:f2}");

//Console.WriteLine($"{Math.E:f1}");

//Console.Write("Введите число а:");
//int a = int.Parse(Console.ReadLine());
//Console.WriteLine($"Вы ввели число {a}");

//Console.WriteLine("1 13 49");
//Console.WriteLine("7  15  100");

//try
//{
//    Console.Write("Введите а:");
//    double a = double.Parse(Console.ReadLine());
//    Console.Write("Введите в:");
//    double b = double.Parse(Console.ReadLine());
//    Console.Write("Введите c:");
//    double c = double.Parse(Console.ReadLine());
//    double d = ((-b + Math.Sqrt(b * b - 4 * a * c)) / (2 * a));
//    Console.WriteLine($"{d:f2}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//1
//try
//{
//    Console.Write("Введите расстояние в см:");
//    int sm = int.Parse(Console.ReadLine());
//    int m = sm / 100;
//    Console.WriteLine($"Полных метров:{m}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//2
//Console.Write("Введите массу в кг:");
//int kg = int.Parse(Console.ReadLine());
//int ct = kg / 100;
//Console.WriteLine($"Полных центнеров:{ct}");
//3
//Console.Write("Введите массу в кг:");
//int kg = int.Parse(Console.ReadLine());
//int t = kg / 1000;
//Console.WriteLine($"Полных тонн:{t}");
//4
//Console.Write("Введите расстояние в метрах:");
//int m = int.Parse(Console.ReadLine());
//int km = m / 1000;
//Console.WriteLine($"Полных километров:{km}");
//5
//Console.Write("С некоторого момента прошло 234 дня, значит ");
//int n = 234 / 7;
//Console.WriteLine($"Полных недель:{n}");
//6
//Console.Write("Введите n:");
//int n = int.Parse(Console.ReadLine());
//int hour = n / 3600;
//int minute = (n % 3600) / 60;
//int second =  n % 60;
//Console.WriteLine($"а)Полных часов с начала суток: {hour}");
//Console.WriteLine($"б)Полных минут с начала очередного часа: {minute}");
//Console.WriteLine($"в)Полных секунд с начала очередной минуты: {second}");
//7
//Console.Write("прямоугльник размерами 543 на 130 мм можно разделить на ");
//int nk = (543 * 130) / (130 * 130);
//Console.WriteLine($"{nk} квадрата.");
//8
//try 
//{ 
//Console.Write("Введите четырехзначное число: ");
//int n = int.Parse(Console.ReadLine());
//int e = n % 10;
//int d = n % 100 / 10;
//int s = n % 1000 / 100;
//int t = n / 1000;
//int sum = e + d + s + t;
//Console.WriteLine ($"колличество едениц: {e}");
//Console.WriteLine($"колличество десятков: {d}");
//Console.WriteLine($"колличество сотен: {s}");
//Console.WriteLine($"колличество тысяч: {t}");
//Console.WriteLine($"сумма цифр числа: {sum}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Введите х:");
//    double x = double.Parse(Console.ReadLine());
//    if (x < 4) Console.WriteLine("Первая область");
//    else Console.WriteLine("Вторая область");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//Console.Write("Введите х:");
//double x = double.Parse(Console.ReadLine());
//    Console.Write("Введите у:");
//    double y = double.Parse(Console.ReadLine());
//    double min;
//    if (x > y)
//    {
//        max = x;
//        min = y;
//    }
//    else
//    {
//        max = y;
//        min = x;
//    }
//    Console.WriteLine($"max = {max}, min = {min}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//try
//{
//    Console.Write("Введите a:");
//    double a = double.Parse(Console.ReadLine());
//    Console.Write("Введите b");
//    double b = double.Parse(Console.ReadLine());
//    Console.Write("Введите с");
//    double c = double.Parse(Console.ReadLine());
//    if ((a < b) && (b < c)) Console.WriteLine($"{a}<{b}<{c}");
//    else Console.WriteLine("Не выполняется");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}


//try
//{
//    Console.Write("Введите трехзначное число:");
//    int m = int.Parse(Console.ReadLine());
//    int a = m % 10;
//    int b = m % 10 / 10;
//    int c = m / 100;
//    if (((a == 4) || (b == 4) || (c == 4)) || ((a == 7 || b == 7 || c == 7)))
//        Console.WriteLine("да");
//    else Console.WriteLine("нет");
//    if (((a == 3) || (b == 3) || (c == 3)) || ((a == 6) || (b == 6) || (c == 6)) || ((a == 9) || (b == 9) || (c == 9))) Console.WriteLine("да");
//    else Console.WriteLine("нет");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//6.1
//int s = 0;
//int k = 0;
//int n;
//do
//{
//    try
//    {
//        Console.Write("Введите число: ");
//        n = int.Parse(Console.ReadLine());
//        s += n;
//        k++;
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(ex.Message);
//    }
//}
//while (n != 0);
//k--;
//Console.WriteLine($"Ссума чисел:{s}, колличество:{k}");

//6.2

//double s =0;
//int k = 0;
//do
//{
//    try
//    {
//        int n = int.Parse(Console.ReadLine());
//        if (n < 0) break;
//        s += n;
//        k++;
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(ex.Message);
//    }
//}
//while (true);
//Console.WriteLine($"Среднее арифметическое: {s/k:f2}");

//int s = 0;
//int i = 0;
//while (i < 100)
//{
//    i++;
//    if (i % 5 == 0) continue;
//    s += i;
//}
//Console.WriteLine($"S={s}");

//for (int i = 35; i <= 87; i++)
//{
//    if (i % 7 == 1 || i % 7 == 2 || i % 7 == 5) Console.Write(i + "");
//}

//try
//{
//int n = 0;
//do
//{
//    Console.Write("Введите n: ");
//    n = int.Parse(Console.ReadLine());
//    if (n < 0) Console.WriteLine("Введите положительное число");
//}
//while (n < 0);
//long F = 1;
//for (int i = 1; i <= n; i++) F *= i;
//Console.WriteLine($"Факториал {n}:{F}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}





//Массивы
//int[] mas1= new int[5];
//int [] mas2= {1, 4, 2, 9, 3 };

//Ввод в ручную
//int[] mas4 = new int[5];
//for (int i = 0; i<mas4.Length; i++)
//    mas4[i] =int.Parse(Console.ReadLine());
//for (int i = 0; i < mas4.Length; i++)
//    Console.Write($"{mas4[i]}");

//Ввод по формуле
//int[] mas5 = new int[5];
//for (int i = 0; i<mas5.Length; i++)
//{
//    mas5[i] = 2 * i + 1;
//    Console.Write($"{mas5[i]}");
//}
//Console.WriteLine();

//использование случайных чисел
//Random rnd = new Random();
//int[] mas6 = new int[rnd.Next(5, 15)];
//for (int i = 0; i < mas6.Length; i++)
//{
//    mas6[i] = rnd.Next(1,100);
//    Console.Write($"{mas6[i]}");
//}

//Дан целочисленный массив состоящий из 10 элементов. Элементы массива принимают значения в интервале [-7; 7].
//Найдите последнее вхождение в массив элемента n (n вводится с клавиатуры). Подсчитайте количество элементов массива меньших n. 

//int[] mas = new int[10];
//Random rnd = new Random();
//for (int i = 0; i < mas.Length; i++)
//{
//    mas [i] = rnd.Next(-7,8); //до 7, так как последнее значение не включается
//    Console.Write($"{mas[i]}");
//}
//Console.WriteLine();
//Console.WriteLine("Введите n:");
//int n =int .Parse(Console.ReadLine());
//int index = -1;
//int less_n = 0;
//for (int i = 0;i < mas.Length;i++)
//{
//    if (mas[i] == n) index = i;
//    if (mas[i] < n) less_n++;
//}
//Console.WriteLine($"Индекс последнего вхождения {n}={index}");
//Console.WriteLine($"Колличество элементов меньших {n} = {less_n}");

//Дан целочисленный массив состоящий из n элементов. Элементы массива принимают значения в интервале [-10; 10].
//Найдите максимальный элемент массива 
//Console.Write("Введите n:");
//int n = int.Parse(Console.ReadLine());
//Random rnd= new Random();
//int[] mas = new int[n];
//for (int i = 0; i < mas.Length; i++)
//{
//    mas[i] = rnd.Next(-10,11);
//    Console.Write($"{mas[i]}");
//}
//Console.WriteLine();
//int max = mas[0];
//for (int i=1; i<mas.Length; i++)
//{
//    if (mas[i] > max) max = mas[i];
//}
//Console.WriteLine($"max = {max}");

//Самый долгий, но простой способ
//Random rnd = new Random();
//int[] mas = new int[rnd.Next(10, 20)];
//for  (int i = 0; i < mas.Length; i++)
//{
//    mas [i] = rnd.Next(10,100);
//    Console.Write($"{mas[i]}");
//}
//Console.WriteLine();
//for  (int i = 0;i < mas.Length - 1; i++)
//{
//    for (int j = i+1; j < mas.Length; j++)
//    {
//        if (mas[i] > mas[j])
//        {
//            int temp = mas[i];
//            mas[i] = mas[j];
//            mas[j] = temp;
//        }
//    }
//}
//foreach (int i in mas)Console.Write($"{i}");
//Console.WriteLine();

//Найти сумму элементов одномерного массива, заданного случайным образом на интервале [-13;11;].
//Размерность вводится с клавиатуры. 
//Console.Write("Введите размер массива");
//int n = int.Parse(Console.ReadLine());
//Random rnd = new Random();
//int s = 0;
//for (int i = 0; ; i++)
//{
//    mas[i] = rnd.Next(-13, 12);
//    Console.WriteLine($"{mas[i]}");
//    s += mas[i];
//}
//Console.Write($"s={s}");

//Сформировать и вывести на экран массив, элементы которого заданы случайным образом на интервале [-19, 26]
//(размерность вводится с клавиатуры). Найти произведение элементов с нечетными номерами.
//Console.Write("Введите размер массива");
//int n = int.Parse(Console.ReadLine());
//int[] mas=new int[n];
//Random rnd = new Random();
//int p = 0;
//for (int i = 0; i<mas.Length; i++)
//{
//    mas[i] = rnd.Next(-19, 27);
//    Console.WriteLine($"{mas[i]}");
//    if (i%2!=0) p *= mas[i];
//}
//Console.Write($"s={p}");

//В заданном одномерном  массиве, состоящем из n целых чисел, подсчитать количество нулей.


//Random random = new Random();
//double[] mas = new double[12];
//for (int i = 0; i < mas.Length; i++)
//{
//    mas[i] = random.NextDouble() * 100;
//    Console.Write($"{mas[i]:F2}");
//}
//Console.WriteLine();
//double min = mas[0];
//int index = 0;
//for (int i = 1; i < mas.Length; i++)
//{
//    if (mas[i] < min)
//    {
//        min = mas[i]; index = i;
//    }
//}
//Console.WriteLine($"Сумма минимального элемента {min:F2} и его индекса {index}:{min + index:F2}");

//Двумерный массив
//Random rnd = new Random();
//int[,] mas = new int[4, 4];
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        mas[i, j] = rnd.Next(5, 6);
//        Console.WriteLine($"{mas[i, j]}");
//    }
//    Console.WriteLine();
//}

//int min = mas[0, 0];
//int[,] mas = new int[4, 4];
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        if (mas[i,j] < min) min = mas[i,j];
//    }
//    Console.WriteLine();
//}
//Console.WriteLine($"{min}");

//for(int i = 0; i< mas.GetLength(0); i++)
//{
//    for(int j = 0; j < mas.GetLength(1); i++)
//    {
//        if (mas[i, j] % 2 == 0) mas[i, j] *= 2;
//        else mas[i, j] *= 3;
//        Console.WriteLine($"{mas[i,j]}");
//    }
//    Console.WriteLine();
//}


//Random rnd = new Random();
//int n = rnd.Next(3, 10);
//int[,] mas = new int [n,n];
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        mas[i, j] = rnd.Next(-3, 4);
//        Console.WriteLine($"{mas[i, j]}");
//    }
//    Console.WriteLine();
//}
//double S  = 0;
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        if (i == j) S += mas[i, j];
//    }
//}
//Console.WriteLine($"{S / mas.GetLength(0);F2}");
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        if (mas[i, j]<0) mas[i,j] = Math.Abs(i,j);
//        Console.WriteLine($"{mas[i, j]}");
//    }
//}
//S =0;
//for (int i = 0; i < mas.GetLength(0); i++)
//{
//    for (int j = 0; j < mas.GetLength(1); j++)
//    {
//        if (i == j) S += mas[i, j];
//    }
//}
//Console.WriteLine($"{S/mas.GetLength(0):F2}");

//Базовый уровень вариант 30
//char[,] matrix = new char[5, 7];
//Random random = new Random();
//for (int i = 0; i < matrix.GetLength(0); i++)
//{ 
//    for (int j = 0; j < matrix.GetLength(1); j++)
//    {
//        matrix[i,j] = (char)random.Next(40,70);
//        Console.Write(matrix[i,j]+"");
//    }
//    Console.WriteLine();
//}
//int sum = 0;
//for (int i = 0; i < matrix.GetLength(0); i++)
//{
//    for(int j = 0; j<matrix.GetLength(1); j++)
//    {
//        if (char.IsDigit(matrix[i,j])) sum += int.Parse(matrix[i,j].ToString())
//    }
//}
//Console.WriteLine("Sum" +sum);

//Средний уровень вариант 30 
//char[] mas = new char[15];
//for (int i = 0; i < mas.Length; i++)
//    mas[i] = char.Parse(Console.ReadLine()!);
//string word=Console.ReadLine()!;
//int count = 0;
//int wordLenght = word.Length;
//for (int i = 0; i< mas.Length - wordLenght; i++)
//{
//    bool match = true;
//    for (int j = 0; j< wordLenght; j++)
//    {
//        if (mas[i+j] != word[j])
//        {
//            match = false;
//            break;
//        }
//    }
//    if (match) count++;
//}
//Console.WriteLine($"слово {word} встречается в массиве {count} раз");



//string s = "456-435-2318";
//string pattern = "[0-9]{3}-[0-9]{3}-[0-9]{4}$";
//if (Regex.IsMatch(s, pattern, RegexOptions.IgnoreCase)) Console.WriteLine("OK");
//else Console.WriteLine("NO");
Console.WriteLine();
