double budget = double.Parse(Console.ReadLine());
string category = Console.ReadLine();
int peopleCount = int.Parse(Console.ReadLine());
double transport = 0;
double ticketPrice = 0;


if (peopleCount >= 1 && peopleCount <= 4)
{
    transport = budget * 0.75;
}
if (peopleCount >= 5 && peopleCount <= 9)
{
    transport = budget * 0.6;
}
if (peopleCount >= 10 && peopleCount <= 24)
{
    transport = budget * 0.50;
}
if (peopleCount >= 25 && peopleCount <= 49)
{
    transport = budget * 0.40;
}
if (peopleCount >= 50)
{
    transport = budget * 0.25;
}
if (category == "VIP")
{
    ticketPrice = 499.99;
}
if (category == "Normal")
{
    ticketPrice = 249.99;
}
double money = budget - (peopleCount * ticketPrice) - transport;
if (money >= 0)
{
    Console.WriteLine($"Yes! You have {money:f2} leva left.");
}
if (money < 0)
{
    Console.WriteLine($"Not enough money! You need {Math.Abs(money):f2} leva.");
}