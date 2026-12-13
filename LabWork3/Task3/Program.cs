Console.Write("Введите x: ");
double x = double.Parse(Console.ReadLine());

Console.Write("Введите a: ");
double a = double.Parse(Console.ReadLine());

double y;

if (x < 0)
{
    y = a + Math.Pow(x, 3);
    Console.WriteLine(Math.Round(y, 2));
}
else if (x >= 0 && x < 3)
{
    y = Math.Sin(x) + Math.Cos(a);
    Console.WriteLine(Math.Round(y, 2));
}
else if (x >= 3 && x < 5)
{
    if (a - x == 0)
    {
        Console.WriteLine("Результат вычислить невозможно");
    }
    else
    {
        y = 1 / (a - x);
        Console.WriteLine(Math.Round(y, 2));
    }
}
else
{
    if (x - a < 0)
    {
        Console.WriteLine("Результат вычислить невозможно");
    }
    else
    {
        y = Math.Sqrt(x - a);
        Console.WriteLine(Math.Round(y, 2));
    }
}
