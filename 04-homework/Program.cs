using System.Collections.ObjectModel;

namespace _04_homework
{
    partial class Freezer
    {
        private int tempreture;

        public int Tempreture // value
        {
            get { return tempreture; }
            set {
                if (value > minTempreture && value < maxTempreture)
                {
                    tempreture = value;
                }
                else
                {
                    tempreture = 0;
                }
            }
        }


        private readonly int minTempreture = -20;
        private readonly int maxTempreture = 20;
        private int height;

        public int Height
        {
            get { return height; }
            set
            {
                if (value > 0 && value < 70)
                    height = value;
                else
                    height = 0;
            }
        }

        private int width;

        public int Width
        {
            get { return width; }
            set
            {
                if (value > 0 && value < 20)
                    width = value;
                else
                    width = 0;
            }
        }

        private readonly int maxSize = 10;

        public string TypeFreezing { get; set; }
        public string TypeMarka { get; set; }
        static int count;
        static string color;

        

    }

    internal class Program
    {
        Freezer freezer = new Freezer(-5);
        static void Main(string[] args)
        {
            Freezer[] freezers = new Freezer[5];
        }
    }
}
