Console.Write("Kullanıcı Adı :");
string username = Console.ReadLine();
Console.Write("Şifreniz:");
string password = Console.ReadLine();
if (username == "oyku" && password == "12345")
{
    Console.Write("hoşgeldiniz");
}
else
{
    Console.Write("hatalı giriş yaptınız .");
}