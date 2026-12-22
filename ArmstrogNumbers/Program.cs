int carpım = 1;
int basamak = 0;
int toplam = 0;
int y = 0;
int z = 0;
Console.Write("sayı değeri giriniz:");
int x = Convert.ToInt32(Console.ReadLine());
y = x;
while (y != 0)
{
    y = y / 10;
    basamak++;
}
z = x;
y = x;
while(y != 0)
{
    y = y % 10;
    carpım = 1;
    for(int i= 0; i < basamak; i++)
    {
        carpım = carpım * y;
    }
    toplam = toplam + carpım;
    z = z / 10;
    y = z;
}
if (x==toplam)
{
    Console.WriteLine("Armstrong sayıdır");
}
else
{
    Console.WriteLine("Armstrong sayı değildir.");
}