using System;

// Give alias to namespaces/classes
using SStudent = SchoolNamespace.Student;
using UStudent = UniversityNamespace.Student;

namespace SchoolNamespace
{
    public class Student
    {
        public string Name { get; set; }
    }
}

namespace UniversityNamespace
{
    public class Student
    {
        public string UniversityName { get; set; }
    }
}

class Program
{
    static void Main()
    {
        // Using alias for SchoolNamespace.Student
        SStudent s1 = new SStudent { Name = "Indira" };
        Console.WriteLine("School Student: " + s1.Name);

        // Using alias for UniversityNamespace.Student
        UStudent s2 = new UStudent { UniversityName = "Oxford" };
        Console.WriteLine("University Student: " + s2.UniversityName);
    }
}
