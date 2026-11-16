namespace ClassLibraryAnactasia
{
    public class ClassMy
    {
        public static double matrix(double[,] mas)
        {
            double S = 0;
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                    if (i + j < 6)
                    {
                        S += mas[i, j];
                    }
            }
            return S;
        }
    }
}
