#region firstTask
string line = "fd gffg";
Console.WriteLine($"line: {line}");

int position;
string word;

Console.WriteLine("<-_-> enter position you want to paste word <-_->");
position = int.Parse(Console.ReadLine());
Console.WriteLine("<-_-> enter word you want to paste <-_->");
word = Console.ReadLine();
line = line.Insert(position, word);

Console.WriteLine("\nsuccess!");
Console.WriteLine($"line: {line}");
#endregion

#region secondTask
string textik;
Console.WriteLine("\n\n\n<0_0> enter word <0_0>");
textik = Console.ReadLine();

string textikReversed = "";

for (int i = textik.Length-1; i >= 0; i--)
{
    textikReversed += textik[i];
}

if (textikReversed == textik) Console.WriteLine("your word is palindrom!");
else Console.WriteLine("your word is not palindrom!");
#endregion