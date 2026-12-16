using System.Drawing;

namespace _04_homework
{
    partial class Freezer
    {
        static Freezer()
        {
            count = 0;
            color = "white";
        }

        public Freezer()
        {
            Tempreture = 0;
        }

        public Freezer(int tempreture)
        {
            Tempreture = tempreture;
        }

        public override string ToString()
        {
            return $"tempreture: {tempreture}";
        }

        public void printSpecs()
        {
            Console.WriteLine($"minimal tempreture: {minTempreture}, maximal tempreture: {maxTempreture}");
        }
    }
}
