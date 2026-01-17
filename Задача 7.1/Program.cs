
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //string n = Console.ReadLine();

        double h = 0;
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Введите a{i}: ");
            h += double.Parse(Console.ReadLine());
        }
        
            Console.WriteLine($"{h}");
    }
}