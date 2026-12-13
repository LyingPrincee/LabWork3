Console.Write("Введите год: ");
int year = int.Parse(Console.ReadLine());

Console.Write("Введите номер месяца: ");
int month = int.Parse(Console.ReadLine());

if (year <= 0 || month < 1 || month > 12)
{
    Console.WriteLine("Некорректные данные");
}
else
{
    bool leapYear = false;

    if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
    {
        leapYear = true;
    }

    int days = 0;
    string season = "";

    switch (month)
    {
        case 1:
        case 3:
        case 5:
        case 7:
        case 8:
        case 10:
        case 12:
            days = 31;
            break;

        case 4:
        case 6:
        case 9:
        case 11:
            days = 30;
            break;

        case 2:
            if (leapYear)
            {
                days = 29;
            }
            else
            {
                days = 28;
            }
            break;
    }

    if (month == 12 || month == 1 || month == 2)
    {
        season = "зима";
    }
    else if (month >= 3 && month <= 5)
    {
        season = "весна";
    }
    else if (month >= 6 && month <= 8)
    {
        season = "лето";
    }
    else
    {
        season = "осень";
    }

    if (leapYear)
    {
        Console.Write("Високосный, ");
    }
    else
    {
        Console.Write("Невисокосный, ");
    }

    Console.WriteLine(days + ", " + season);
}