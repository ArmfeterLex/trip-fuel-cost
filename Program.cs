using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Введите расстояние поездки (в км), расход автомобиля (л/100км) и цену бензина за 1 литр (в рублях)");
        double s = double.Parse(Console.ReadLine());
        double p = double.Parse(Console.ReadLine());
        double L = double.Parse(Console.ReadLine());
        double z = Math.Round(s * p / 100 * L, 2);
        Console.WriteLine("Стоимость поездки составляет {0:f2} рублей", z);
        Console.ReadKey();
    }
}