using ClassLibraryAnactasia;
Random random = new Random();
double[,] mas = new double[7,7];
for (int i = 0; i < 7; i++)
for (int j = 0; j < 7; j++)
    {
        mas[i,j]=random.NextDouble()*10;
    }
Console.WriteLine(); 
Console.WriteLine($"{ClassMy.matrix(mas)}");
