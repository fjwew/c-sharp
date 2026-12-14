using System.Globalization;

string name;// references --> null;name = "Olena";

name = "Ira";
string sname = "Oliunuk";

string fullaname = name + " " + sname;// concantenationConsole.WriteLine($"Fullname : {fullaname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' }; // string greeting = new string(letters);string greeting = new string(letters,1,3);Console.WriteLine($"Greeting : {greeting}");

string[] words = { "Hello ", " my ", " dear ", " friend ", "!" };
string.Join(" - ", words);

Console.WriteLine("---------------------------------");
for (int i = 0; i < words.Length; i++)
{
    Console.Write(words[i]);
}
Console.WriteLine("\n---------------------------------");
foreach (string w in words)
{
    Console.Write(w);
}
Console.WriteLine("\n---------------------------------");
string message = string.Join(" - ", words);
Console.WriteLine($"message: {message}");
Console.WriteLine("---------------------------------");

string[] splitedWords = message.Split(" - ", StringSplitOptions.None);
foreach (var item in splitedWords)
{
    Console.WriteLine(item);
}

DateTime dateTimeNow = DateTime.Now;

DateTime vacation = new DateTime(2026, 12, 18);

TimeSpan difference = vacation - dateTimeNow;
Console.WriteLine("---------------------------------");
Console.WriteLine(difference);
Console.WriteLine("---------------------------------");
Console.WriteLine($"milliseconds: {difference.Milliseconds}");
Console.WriteLine($"seconds: {difference.Seconds}");
Console.WriteLine($"minutes: {difference.Minutes}");
Console.WriteLine($"hours: {difference.Hours}");
Console.WriteLine($"days: {difference.Days}");
Console.WriteLine("---------------------------------");
Console.WriteLine($"total milliseconds: {difference.TotalMilliseconds}");
Console.WriteLine($"total seconds: {difference.TotalSeconds}");
Console.WriteLine($"total minutes: {difference.TotalMinutes}");
Console.WriteLine($"total hours: {difference.TotalHours}");
Console.WriteLine($"total days: {difference.TotalDays}");
Console.WriteLine("---------------------------------");
dateTimeNow = dateTimeNow.AddDays(17);
dateTimeNow = dateTimeNow.AddHours(7);
dateTimeNow = dateTimeNow.AddMinutes(54);
dateTimeNow = dateTimeNow.AddSeconds(25);
Console.WriteLine(dateTimeNow);

decimal money = 35.08m;

Console.OutputEncoding = System.Text.Encoding.Unicode;
CultureInfo culture = new CultureInfo("uk-UA");
Console.WriteLine($"price: {money}{money.ToString("C2", culture)}");
// 67
string nullStr = null;

if (nullStr != null)
{
    nullStr.ToLower();
}

nullStr?.ToLower();









