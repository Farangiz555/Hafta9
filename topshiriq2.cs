using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Nechta raqam bor? ");
        int soni;
        while (!int.TryParse(Console.ReadLine(), out soni) || soni <= 0)
        {
            Console.Write("Nechta raqam bor? ");
        }

        for (int i = 1; i <= 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{i} x {j} = {i * j}");
            }
        } // 'i' sikli uchun yopuvchi qavs
    } // Main metodi uchun yopuvchi qavs
} // Program klassi uchun yopuvchi qavs
