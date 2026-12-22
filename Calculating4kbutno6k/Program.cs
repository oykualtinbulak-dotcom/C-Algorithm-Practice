int x = 1;
int y = 100;
for (y = 100; y >= x; y--)
{
    if(y%4==0 && y % 6 != 0)
    {
        Console.WriteLine(y);
    }
    else
    {
        continue;
    }
}
