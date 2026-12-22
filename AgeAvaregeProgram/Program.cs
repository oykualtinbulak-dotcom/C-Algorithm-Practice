namespace deneme
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Math:");
            double Math = Convert.ToDouble(Console.ReadLine());
            Console.Write("English :");
            double English = Convert.ToDouble(Console.ReadLine());
            Console.Write("Science :");
            double Science = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ortalamanız :");
            double result = Math + English + Science;
            result /= 3;
            Console.Write(result);
        }
    }
}
