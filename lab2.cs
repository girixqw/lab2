Console.WriteLine("Введите a");
double a = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите b");
double b = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите c");
double c = Convert.ToDouble(Console.ReadLine());
if (a == -b || a == -c || b == -c)
{
    Console.WriteLine("Да");
}
else
{
    Console.WriteLine("Нету");
}