/*
namespace TMSCore.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public double Gpa { get; set; }
    }
}
*/

namespace TMSCore.Models
{
    public class Student
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public decimal GPA { get; set; }
    }
}

class Course
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int Capacity { get; set; }
}