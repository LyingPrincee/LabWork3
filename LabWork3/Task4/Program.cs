Console.Write("Введите сумму покупки: ");
double sum = double.Parse(Console.ReadLine());

double discount = 0;

if (sum > 5000)
{
    discount = 10;
}
else if (sum > 1000)
{
    discount = 5;
}

double payment = sum - sum * discount / 100;

payment = Math.Round(payment, 2);

Console.WriteLine("Сумма к оплате: " + payment);

Console.Write("Введите внесенную сумму: ");
double money = double.Parse(Console.ReadLine());

if (money == payment)
{
    Console.WriteLine("Спасибо!");
}
else if (money > payment)
{
    double change = money - payment;
    Console.WriteLine("Возьмите сдачу " + Math.Round(change, 2) + " руб");
}
else
{
    double debt = payment - money;
    Console.WriteLine("Требуется доплатить " + Math.Round(debt, 2) + " руб");
}
