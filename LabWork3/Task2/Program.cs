Console.Write("Введите сумму в рублях: ");
double rub = double.Parse(Console.ReadLine());

Console.Write("Введите валюту (USD или EUR): ");
string currency = Console.ReadLine();

double result;

if (currency == "USD")
{
    result = rub / 84.24;
    Console.WriteLine(Math.Round(result, 2));
}
else if (currency == "EUR")
{
    result = rub / 97.3;
    Console.WriteLine(Math.Round(result, 2));
}
else
{
    Console.WriteLine(rub);
}
