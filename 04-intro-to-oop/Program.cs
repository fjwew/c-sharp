namespace _04_intro_to_oop
{
    
    /*
    specificators:
    private
    protected
    public

    internal // class can be used in current project
    protected internal // can be used by legacy classes in current project
    */
    internal class myCSharpClass
    {
        private int number;
        private string name;
        private const float PI = 3.14f;
        private readonly int id = 10;

        public myCSharpClass()
        {
            id = 100;
        }

    }

    internal class derivedClass : myCSharpClass // public
    {

    }

    class Point
    {
        private int x;
        private int y;

        public void print()
        {
            Console.WriteLine($"x - {x}, y - {y}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Point point = new Point();
            point.print();
        }
    }
}
