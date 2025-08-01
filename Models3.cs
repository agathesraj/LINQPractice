using System;
using System.Collections.Generic;

namespace LINQMasteryTests.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
    }

    public class Enrollment
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public double Grade { get; set; } // 0.0 - 4.0 scale
    }

    public static partial class SampleData
    {
        public static List<Course> GetCourses() => new List<Course>
        {
            new Course { Id = 1, Title = "Calculus", Credits = 4 },
            new Course { Id = 2, Title = "Physics", Credits = 3 },
            new Course { Id = 3, Title = "Chemistry", Credits = 3 },
            new Course { Id = 4, Title = "Literature", Credits = 2 }
        };

        public static List<Enrollment> GetEnrollments() => new List<Enrollment>
        {
            new Enrollment { StudentId = 1, CourseId = 1, Grade = 3.7 },
            new Enrollment { StudentId = 1, CourseId = 2, Grade = 3.5 },
            new Enrollment { StudentId = 2, CourseId = 2, Grade = 2.8 },
            new Enrollment { StudentId = 2, CourseId = 3, Grade = 3.0 },
            new Enrollment { StudentId = 3, CourseId = 1, Grade = 3.9 },
            new Enrollment { StudentId = 3, CourseId = 4, Grade = 3.2 },
            new Enrollment { StudentId = 4, CourseId = 3, Grade = 2.5 },
            new Enrollment { StudentId = 5, CourseId = 4, Grade = 3.8 }
        };
    }
}
