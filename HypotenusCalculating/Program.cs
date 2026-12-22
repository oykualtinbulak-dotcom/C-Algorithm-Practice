Console.Write("A değeri:");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("B değeri:");
double b = Convert.ToDouble(Console.ReadLine());
double result= (a*a)+(b*b);
double result1 = Math.Sqrt(result);
Console.Write("Sonuç(hipotenüs):" + result1);