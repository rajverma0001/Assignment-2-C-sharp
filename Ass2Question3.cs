using System;

namespace AssignmentLab2
{
    class Student
    {
        public string Name = "Neetu";
        protected string Department = "MCA";
        internal double CGPA = 7.5;
    }

    class GraduateStudent : Student
    {
        public void ShowData()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Department);
            Console.WriteLine(CGPA);
        }
    }

    class Program1
    {
        static void Main()
        {
            GraduateStudent g = new GraduateStudent();
            g.ShowData();
        }
    }
}