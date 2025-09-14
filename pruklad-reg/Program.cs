using System.Text.RegularExpressions;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("---Заміна слова в рядку---");

Console.WriteLine("Введіть рядок : ");
string ryd = Console.ReadLine();
Console.WriteLine("Введіть слово : ");
string slovo =Console.ReadLine();
Console.WriteLine("Введіть слово на яке буде заміна : ");
string zanima = Console.ReadLine();
string pattern = $@"\b{Regex.Escape(slovo)}\b";

if (Regex.IsMatch(ryd, pattern, RegexOptions.IgnoreCase))
{
    string newRyd = Regex.Replace(ryd, pattern, zanima, RegexOptions.IgnoreCase);
    Console.WriteLine($"\nНовий рядок : {newRyd}");
}
else
{
    Console.WriteLine($"\nСлово '{slovo}' відсутній в рядку");
}

Console.WriteLine("\n------------------------------------");
Console.WriteLine("\n---Перевірка логіна---");
Console.WriteLine("Введіть логін: ");
Console.WriteLine("Введіть логін: ");
string login = Console.ReadLine();
Regex regex = new Regex(@"^\p{L}\w{1,9}$");

if (regex.IsMatch(login))
{
    Console.WriteLine("Логін успішно зареєстровано");
}
else if (Regex.IsMatch(login, @"^\d"))
{
    Console.WriteLine("Логін не може починатися з цифри");
}
else
{
    Console.WriteLine("Логін повинен бути від 2 до 10 символів");
}