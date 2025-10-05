int young = int.Parse(Console.ReadLine());
int old = int.Parse(Console.ReadLine());
string track = Console.ReadLine();
double youngPrice = 0;
double oldPrice = 0;
double totalPrice = 0;
double discount = 0;

if (track == "trail")
{
    youngPrice += 5.50;
    oldPrice += 7;
    totalPrice = ((youngPrice * (double)young) + (oldPrice * (double)old)) * 0.95;
}
if (track == "cross-country")
{
    youngPrice += 8;
    oldPrice += 9.50;
    if (young + old >= 50)
    {
        discount = ((youngPrice * (double)young) + (oldPrice * (double)old)) * 0.25;
    }
    totalPrice = ((youngPrice * (double)young) + (oldPrice * (double)old) - discount) * 0.95 ;
}
if (track == "downhill")
{
    youngPrice += 12.25;
    oldPrice += 13.75;
    totalPrice = ((youngPrice * (double)young) + (oldPrice * (double)old)) * 0.95;
}
if (track == "road")
{
    youngPrice += 20;
    oldPrice += 21.50;
    totalPrice = ((youngPrice * (double)young) + (oldPrice * (double)old)) * 0.95;
}
Console.WriteLine($"{totalPrice:f2}");