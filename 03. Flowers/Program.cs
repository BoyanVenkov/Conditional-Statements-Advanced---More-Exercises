double chrisantemas = double.Parse(Console.ReadLine());
double roses = double.Parse(Console.ReadLine());
double tulips = double.Parse(Console.ReadLine());
string season = Console.ReadLine();
char holiday = char.Parse(Console.ReadLine());

double chrisantemasPrice = 0;
double rosesPrice = 0;
double tulipsPrice = 0;
double bouquet = 0;

if (season == "Spring" || season == "Summer")
{
    chrisantemasPrice = 2;
    rosesPrice = 4.10;
    tulipsPrice = 2.50;
}
if (season == "Autumn" || season == "Winter")
{
    chrisantemasPrice = 3.75;
    rosesPrice = 4.50;
    tulipsPrice = 4.15;
}

if (holiday == 'Y')
{
    chrisantemasPrice *= 1.15;
    rosesPrice *= 1.15;
    tulipsPrice *= 1.15;
}
bouquet = (chrisantemas * chrisantemasPrice) + (roses * rosesPrice) + (tulips * tulipsPrice);
if (season == "Spring" && tulips > 7)
{
    bouquet *= 0.95;
}
if (season == "Winter" && roses >= 10)
{
    bouquet *= 0.90;
}
if (chrisantemas + roses + tulips > 20)
{
    bouquet *= 0.80;
}
Console.WriteLine($"{bouquet + 2:f2}");