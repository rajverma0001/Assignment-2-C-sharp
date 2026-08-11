using System;

namespace AssignmentLab2
{
    class ResearchStudent : Student
    {
        public void ShowData()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Department);
            Console.WriteLine(College);
        }
    }

    class Ass2Question5
    {
        static void Main()
        {
            ResearchStudent r = new ResearchStudent();
            r.ShowData();
        }
    }
}