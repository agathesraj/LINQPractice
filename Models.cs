using System.Collections.Generic;

namespace LINQMasteryTests.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
    }

    public static partial class SampleData
    {
        public static List<Student> GetStudents() => new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Age = 20, Major = "Math" },
            new Student { Id = 2, Name = "Bob", Age = 22, Major = "Physics" },
            new Student { Id = 3, Name = "Charlie", Age = 21, Major = "Math" },
            new Student { Id = 4, Name = "Diana", Age = 23, Major = "Chemistry" },
            new Student { Id = 5, Name = "Eve", Age = 20, Major = "Physics" }
        };
    }
}
