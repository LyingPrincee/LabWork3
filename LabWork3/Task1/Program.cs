Console.Write("Введите первую сторону: ");
double a = double.Parse(Console.ReadLine());

Console.Write("Введите вторую сторону: ");
double b = double.Parse(Console.ReadLine());

Console.Write("Введите третью сторону: ");
double c = double.Parse(Console.ReadLine());

if (a + b > c && a + c > b && b + c > a)
{
    if (a == b && b == c)
    {
        Console.WriteLine("Существует, равносторонний");
    }
    else if (a == b || a == c || b == c)
    {
        Console.WriteLine("Существует, равнобедренный");
    }
    else
    {
        Console.WriteLine("Существует, разносторонний");
    }
}
else
{
    Console.WriteLine("Не существует");
}
