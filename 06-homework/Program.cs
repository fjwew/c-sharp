namespace _06_homework
{
    class Worker
    {
        #region variables
        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new Exception("invalid name");
            }
        }

        private string surname;
        public string Surname
        {
            get { return surname; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    surname = value;
                else
                    throw new Exception("invalid surname");
            }
        }

        private string lastname;
        public string Lastname
        {
            get { return lastname; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    lastname = value;
                else
                    throw new Exception("invalid lastname");
            }
        }


        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0 && value < 70)
                    age = value;
                else
                    throw new Exception("invalid age");
            }
        }

        private decimal salary ;
        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value > 0 && value < 500000)
                {
                    salary = value;
                }
                else
                    throw new Exception("too small-high salary");
            }
        }

        public override string ToString()
        {
            return $"{name} {surname} {lastname}, {age}\nsalary: {salary}\n\nhired on {hireDate}";
        }

        private DateTime hireDate;
        
        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value < DateTime.Now)
                    hireDate = value;
                else
                    throw new Exception("wrong date");
            }
        }
        #endregion


    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Worker worker = new Worker();
            worker.Name = "olena";
            worker.Surname = "illyushin";
            worker.Lastname = "serhiyivna";
            worker.Age = 37;
            worker.Salary = 70000;
            worker.HireDate = new DateTime(2021, 1, 1);

            Console.WriteLine(worker);
        }
    }
}
