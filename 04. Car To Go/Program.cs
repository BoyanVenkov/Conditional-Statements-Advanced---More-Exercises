double budget = double.Parse(Console.ReadLine());
string season = Console.ReadLine();

double cabrio = 0;
double jeep = 0;

if(budget <= 100)
{
    if (season == "Summer")
    {
        cabrio = budget * 0.35;
        Console.WriteLine($"Economy class");
        Console.WriteLine($"Cabrio - {cabrio:f2}");
    }
    if (season == "Winter")
    {
        jeep = budget * 0.65;
        Console.WriteLine($"Economy class");
        Console.WriteLine($"Jeep - {jeep:f2}");
    }
}
if (budget > 100 && budget <= 500)
{
    if (season == "Summer")
    {
        cabrio = budget * 0.45;
        Console.WriteLine($"Compact class");
        Console.WriteLine($"Cabrio - {cabrio:f2}");
    }
    if (season == "Winter")
    {
        jeep = budget * 0.80;
        Console.WriteLine($"Compact class");
        Console.WriteLine($"Jeep - {jeep:f2}");
    }
}
if (budget > 500)
{
    jeep = budget * 0.90;
    Console.WriteLine($"Luxury class");
    Console.WriteLine($"Jeep - {jeep:f2}");
}