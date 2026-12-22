
int toplam = 0;
Console.Write("sayı giriniz");
int number = Convert.ToInt32(Console.ReadLine());
while(number %2 =0 && number >0)
if (number % 2 != 0)
{
    if (number < 0)
    {
        toplam = toplam + number;
    }
}