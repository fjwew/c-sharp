using object3D;

namespace _06_classesStructures_refOutParams
{

    partial struct myFirstCSharpStruct
    {
        public int myProperty { get; set; }
    }

    partial struct myFirstCSharpStruct
    {
        public int myProperty1 { get; set; }
    }



    struct Point
    {
        public int x { get; set; }
        public int y { get; set; }

    }

    internal class Program
    {
        static void methodWithParams(string name, int count, int[] marks)
        {
            Console.WriteLine($"name - {name}");
            Console.WriteLine($"count of marks - {count}");
            Console.WriteLine("marks: ");
            foreach (var mark in marks)
            {
                Console.Write(mark + " ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // params
            int[] marks = new int[] { 3, 7, 3, 9, 9, 5, 8 };
            methodWithParams("andrew", 7, marks);
            methodWithParams("petrik", 2, new int[] { 7, 3, 4, 7, 2, 9, 5 });
            methodWithParams("kapustochka", 7, [5, 7, 4, 3, 7, 9, 12]);

            object3D.Point p = new object3D.Point();
            Point p1 = new Point();
            p.x = 3;
            p.y = 6;
            p.z = 5;


        }
    }
}


namespace object3D
{
    struct Point
    {
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }
    }
}