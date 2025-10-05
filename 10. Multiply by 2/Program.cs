double input = double.Parse(Console.ReadLine());

while(true)
{
    if (input < 0)
    {
        Console.WriteLine($"Negative number!");
        return;
    }
    Console.WriteLine($"Result: {input * 2:f2}");
    input = double.Parse(Console.ReadLine());
}