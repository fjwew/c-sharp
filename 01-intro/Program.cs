using System.Globalization;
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
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n\n\t                                            ");
            Console.WriteLine("\t   о! украінская! ето українская комната!   ");
            Console.WriteLine("\t                                            ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t                                            ");
            Console.WriteLine("\t   а ето тогда получаєтса.. українци! і о   ");
            Console.WriteLine("\t                                            \n");

            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;

            Nullable<int> k = null;
            int? K = null;

            int A = 4;
            Int32 B = 45;

            int digit = 0;
            string res = "";

            if (digit == null)
                res = "empty";
            else
                res = "full";

            res = (digit == null) ? "empty" : "full";
            res = digit??"empty";








        }   
    }
}