int i = 1;
int count = 0;
Console.Write("sayı giriniz: ");
int y = Convert.ToInt32(Console.ReadLine());
while (y >= i)
{
    while (y % i == 0)
    {
        Console.Write(i + ",");
        count++;
        i++;
    }
    i++;
}
if (y % count == 0)
{
    Console.Write("tau sayısıdr");
}
else
{
    Console.Write("tau sayısı değildir");
}

