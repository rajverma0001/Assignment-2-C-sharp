using System;

namespace AssignmentLab2
{
    class StudentDetail
    {
        public string Name = "Vaibhav Mishra";
        private int Age = 22;
        protected string Department = "MCA";
        internal double CGPA = 7.5;
        protected internal string College = "GLA University";
        private protected string Address = "Pratapgarh";

        public void Display()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Department: " + Department);
            Console.WriteLine("CGPA: " + CGPA);
            Console.WriteLine("College: " + College);
            Console.WriteLine("Address: " + Address);
        }
    }

    class Program
    {
        static void Main0()
        {
            StudentDetail s = new StudentDetail();
            s.Display();
        }
    }
}