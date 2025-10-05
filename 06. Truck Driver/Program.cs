string season = Console.ReadLine();
double km = double.Parse(Console.ReadLine());
double kmPrice = 0;

if (km <= 5000)
{
    if (season == "Spring" || season == "Autumn")
    {
        kmPrice = 0.75;
    }
    else if (season == "Summer")
    {
        kmPrice = 0.90;
    }
    else
    {
        kmPrice = 1.05;
    }
}
else if (km > 5000 && km <= 10000)
{
    if (season == "Spring" || season == "Autumn")
    {
        kmPrice = 0.95;
    }
    else if (season == "Summer")
    {
        kmPrice = 1.10;
    }
    else
    {
        kmPrice = 1.25;
    }
}
else 
{
    if (season == "Spring" || season == "Autumn")
    {
        kmPrice = 1.45;
    }
    else if (season == "Summer")
    {
        kmPrice = 1.45;
    }
    else
    {
        kmPrice = 1.45;
    }
}
Console.WriteLine($"{4*(kmPrice * km) * 0.90:f2}");