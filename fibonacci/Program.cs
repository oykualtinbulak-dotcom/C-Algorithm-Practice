int x = 0;
int y = 1;
int z = 1;
Console.WriteLine(x);
Console.WriteLine(y);
Console.WriteLine(z);
while (true)
{
    x = y + z;
    Console.WriteLine(x);
    if (x >= 34)
    {
        break;
    }
    else
    {
        y = x + z;
        Console.WriteLine(y);
        z = x + y;
        Console.WriteLine(z);
    }
}