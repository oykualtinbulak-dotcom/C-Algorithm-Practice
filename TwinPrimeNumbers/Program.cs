int count1 = 0;
int count2 = 0;
Console.Write("1.Sayıyı Giriniz: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("2.Sayıyı Giriniz: ");
int y = Convert.ToInt32(Console.ReadLine());

for(int i = 1;  i <= x; i++)
{
    if (x % i == 0)
    {
        count1++;
    }
}
for(int i = 1;i <= y; i++)
{
    if(y % i == 0)
    {
        count2++;
    }
}
if(count1-count2==0 || count2 - count1 == 0)
{
    if(x-y==2 || y - x == 2)
    {
        Console.Write("ikiz asaldır");
    }
    else
    {
        Console.Write("İkiz asal değildir");
    }
}
else
{
    Console.Write("ikiz asal değildir");
}