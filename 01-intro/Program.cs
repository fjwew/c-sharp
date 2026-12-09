using System.Text;

namespace _01_intro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Console.WriteLine("enter number -> ");
            string str = Console.ReadLine();

            int number = int.Parse(str);

            Console.WriteLine(str);
            Console.WriteLine(str + "!!!");
            Console.WriteLine(number + 7);
            Console.WriteLine($"you have entered { number + 7 }");

            DateTime now = DateTime.Now;
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToString("d MMMM"));

            bool myBool = true;
            short myShort = 67;
            int myInt = 52;
            float myFloat = 3.14f;
            double myDouble = 5.77d;
            decimal myDecimal = 2.56453453m;

            Console.WriteLine($"{myBool} {myShort} {myInt}");


            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("ето українская комната, а ето українци");

        }
    }
}