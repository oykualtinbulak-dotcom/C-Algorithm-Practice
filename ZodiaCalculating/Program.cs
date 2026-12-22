Console.Write("Enter Your birth Mark as a number (1 12): ");
int month = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Your Birthday:");
int birthdate = Convert.ToInt32(Console.ReadLine());
if (month <0 && month > 12)
{
    Console.Write("geçersiz sayı !");
}
else
{
    if (birthdate > 31 || month > 12)
    {
        Console.Write("geçersiz sayı girdiniz");
    }
    else
    {
        if (month == 3)
        {
            if (birthdate <= 21)
            {
                Console.Write(" balık ");
            }
            else
            {
                Console.Write("koç");
            }
        }
        else if (month == 4)
        {
            if (birthdate <= 20)
            {
                Console.Write("koç");
            }
            else
            {
                Console.Write("boğa");
            }
        }
        else if (month == 5)
        {
            if (birthdate <= 21)
            {
                Console.Write("boğa");
            }
            else
            {
                Console.Write("ikizler");
            }

        }
        else if (month == 6)
        {
            if (birthdate <= 22)
            {
                Console.Write("ikizler");
            }
            else
            {
                Console.Write("yengeç");
            }
        }
        else if (month == 7)
        {
            if (birthdate <= 22)
            {
                Console.Write("yengeç");
            }
            else
            {
                Console.Write("aslan");
            }
        }
        else if (month == 8)
        {
            if (birthdate <= 23)
            {
                Console.Write("aslan");
            }
            else
            {
                Console.Write("başak");
            }

        }
        else if (month == 9)
        {
            if (birthdate <= 22)
            {
                Console.Write("başak");
            }
            else
            {
                Console.Write("terazi");
            }
        }
        else if (month == 10)
        {
            if (birthdate <= 22)
            {
                Console.Write("terazi");
            }
            else
            {
                Console.Write("akrep");
            }
        }
        else if (month == 11)
        {
            if (birthdate <= 21)
            {
                Console.Write("akrep");
            }
            else
            {
                Console.Write("yay");
            }
        }
        else if (month == 12)
        {
            if (birthdate <= 21)
            {
                Console.Write("yay");
            }
            else
            {
                Console.Write("oğlak");
            }
        }
        else if (month == 1)
        {
            if (birthdate <= 21)
            {
                Console.Write("oğlak");
            }
            else
            {
                Console.Write("kova");
            }
        }
        else
        {
            Console.Write("geçersiz sayı girdiniz");
        }
    }

}

