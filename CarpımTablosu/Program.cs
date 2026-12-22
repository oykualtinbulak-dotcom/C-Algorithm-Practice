/*int i = 1;
int j = 1;
while (i <= 10)
{
    Console.WriteLine("1.sayı x 2. sayı :" + i * j);
    j++;

    if (j > 10)
    {
        i++;
        j = 1;          
    }
}
      */
int y ;
int x = 1;
while (x < 10)
{
    for( y = 1;  y < 10; y++)
    {
       Console.WriteLine( x * y);
    }
    y = 1;
    x++;

}