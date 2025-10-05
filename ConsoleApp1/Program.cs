string season = Console.ReadLine();
string group = Console.ReadLine();
double studentCount = double.Parse(Console.ReadLine());
double nightsOut = double.Parse(Console.ReadLine());
double price = 0;
string sport = "";

if (group == "boys" || group == "girls")
{
    if (season == "Winter")
    {
        price = 9.60;
    }
    else if (season == "Spring")
    {
        price = 7.20;
    }
    else
    {
        price = 15;
    }
}
if (group == "mixed")
{
    if (season == "Winter")
    {
        price = 10;
    }
    else if (season == "Spring")
    {
        price = 9.50;
    }
    else
    {
        price = 20;
    }
}
if (studentCount >= 50)
{
    price = studentCount * price * nightsOut * 0.50;
}
else if (studentCount >= 20 && studentCount < 50)
{
    price = studentCount * price * nightsOut * 0.85;
}
else if (studentCount >= 10 && studentCount < 20)
{
    price = studentCount * price * nightsOut * 0.95;
}
else
{
    price = studentCount * price * nightsOut;
}

if (group == "girls" && season == "Winter")
{
    sport = "Gymnastics";
}
else if (group == "girls" && season == "Spring")
{
    sport = "Athletics";
}
else if (group == "girls" && season == "Summer")
{
    sport = "Volleyball";
}
else if (group == "boys" && season == "Winter")
{
    sport = "Judo";
}
else if (group == "boys" && season == "Spring")
{
    sport = "Tennis";
}
else if (group == "boys" && season == "Summer")
{
    sport = "Football";
}
else if (group == "mixed" && season == "Winter")
{
    sport = "Ski";
}
else if (group == "mixed" && season == "Spring")
{
    sport = "Cycling";
}
else if (group == "mixed" && season == "Summer")
{
    sport = "Swimming";
}
Console.WriteLine($"{sport} {price:f2} lv.");