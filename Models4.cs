using System;
using System.Collections.Generic;

namespace LINQMasteryTests.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> CourseIds { get; set; }
    }

    public class Review
    {
        public int ProductId { get; set; }
        public int StudentId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; }
    }

    public class CourseCategory
    {
        public int CourseId { get; set; }
        public string Category { get; set; }
    }

    public static partial class SampleData
    {
        public static List<Teacher> GetTeachers() => new List<Teacher>
        {
            new Teacher { Id = 1, Name = "Dr. Smith", CourseIds = new List<int> { 1, 2 } },
            new Teacher { Id = 2, Name = "Prof. Johnson", CourseIds = new List<int> { 3 } },
            new Teacher { Id = 3, Name = "Ms. Lee", CourseIds = new List<int> { 4 } }
        };

        public static List<Review> GetReviews() => new List<Review>
        {
            new Review { ProductId = 1, StudentId = 1, Rating = 5, Comment = "Great book!" },
            new Review { ProductId = 1, StudentId = 2, Rating = 4, Comment = "Helpful." },
            new Review { ProductId = 2, StudentId = 3, Rating = 3, Comment = "Average pen." },
            new Review { ProductId = 3, StudentId = 4, Rating = 5, Comment = "Excellent laptop!" },
            new Review { ProductId = 4, StudentId = 5, Rating = 2, Comment = "Not accurate." },
            new Review { ProductId = 5, StudentId = 1, Rating = 4, Comment = "Nice backpack." }
        };

        public static List<CourseCategory> GetCourseCategories() => new List<CourseCategory>
        {
            new CourseCategory { CourseId = 1, Category = "Math" },
            new CourseCategory { CourseId = 2, Category = "Science" },
            new CourseCategory { CourseId = 3, Category = "Math" },
            new CourseCategory { CourseId = 4, Category = "Literature" }
        };
    }
}
