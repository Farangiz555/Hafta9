using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Nechta talaba bor? ");
        int soni;
        while (!int.TryParse(Console.ReadLine(), out soni) || soni <= 0)
        {
            Console.Write("Nechta talaba bor? ");
        }

        int i = 1;
        while (i <= 5)
        {
            Console.WriteLine($"Hisoblayapmiz: {i}");
            i++;
        }
    } // Main metodi uchun yetishmayotgan qavs
}
