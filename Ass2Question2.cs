using System;

namespace AssignmentLab2
{
    class Ass2Question2
    {
        public string Name = "Utkarsh";
        private int Age = 22;
        protected string Department = "MCA";
        internal double CGPA = 8.5;
        protected internal string College = "GLA University";
        private protected string Address = "Raebareli";
    }

    class TestStudent
    {
        static void Main1()
        {
            Student s = new Student();

            Console.WriteLine(s.Name);
            Console.WriteLine(s.CGPA);
            Console.WriteLine(s.College);

            // Console.WriteLine(s.Age);
            // Console.WriteLine(s.Department);
            // Console.WriteLine(s.Address);
        }
    }
}