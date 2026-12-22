namespace KDVcalculating
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter A Numer :");
            double number = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter KDV value :");
            double KDV = Convert.ToDouble(Console.ReadLine());
            double result = (number * KDV)/100;
            Console.Write("Result:");
            Console.Write(result + number);
        }
    }
}
