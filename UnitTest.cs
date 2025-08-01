
using System;
using System.Linq;
using Xunit;
using LINQMasteryTests.Models;

namespace LINQMasteryTests
{
    public class UnitTest
    {
        [Fact]
        public void GetAllMathMajors_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get all students whose Major is "Math"
            var mathMajors =

            // Assert
            Assert.NotNull(mathMajors);
            Assert.All(mathMajors, s => Assert.Equal("Math", s.Major));
            Assert.Equal(2, mathMajors.Count());
        }

        [Fact]
        public void GetStudentNamesOrderedByAge_ReturnsNamesInCorrectOrder()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get student names ordered by Age ascending
            var names =

            // Assert
            Assert.NotNull(names);
            var expectedOrder = new[] { "Alice", "Eve", "Charlie", "Bob", "Diana" };
            Assert.Equal(expectedOrder, names);
        }

        [Fact]
        public void GetProductsWithLowStock_ReturnsCorrectProducts()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            // TODO: Write LINQ query to get products with Stock less than 20
            var lowStock =

            // Assert
            Assert.NotNull(lowStock);
            Assert.All(lowStock, p => Assert.True(p.Stock < 20));
            Assert.Single(lowStock);
            Assert.Equal("Laptop", lowStock.First().Name);
        }

        [Fact]
        public void GetTopSpendingStudent_ReturnsCorrectStudent()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var products = SampleData.GetProducts();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to find the student who spent the most (sum of product prices in their orders)
            var topSpender =

            // Assert
            Assert.NotNull(topSpender);
            Assert.Equal("Eve", topSpender.Name);
        }

        [Fact]
        public void GetMostPopularProduct_ReturnsCorrectProduct()
        {
            // Arrange
            var products = SampleData.GetProducts();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to find the product ordered the most times (by count in all orders)
            var mostPopular =

            // Assert
            Assert.NotNull(mostPopular);
            Assert.Equal("Book", mostPopular.Name);
        }

        [Fact]
        public void GetStudentsWithNoOrders_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to find students who have not placed any orders
            var noOrders =

            Console.WriteLine(noOrders);
            // Assert
            Assert.NotNull(noOrders);
            Assert.Empty(noOrders);
        }
        [Fact]
        public void GetAveragePricePerCategory_ReturnsCorrectAverages()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            // TODO: Write LINQ query to get average price per product category
            var avgByCategory =

            // Assert
            Assert.NotNull(avgByCategory);
            Assert.Equal(3, avgByCategory.Count());
            Assert.Contains(avgByCategory, x => x.Category == "Stationery" && Math.Abs(x.AveragePrice - 7.49m) < 0.01m);
            Assert.Contains(avgByCategory, x => x.Category == "Electronics" && Math.Abs(x.AveragePrice - 459.99m) < 0.01m);
            Assert.Contains(avgByCategory, x => x.Category == "Accessories" && Math.Abs(x.AveragePrice - 49.99m) < 0.01m);
        }

        [Fact]
        public void GetOrderCountsPerStudent_ReturnsCorrectCounts()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to get number of orders per student (Id, Name, Count)
            var orderCounts =

            // Assert
            Assert.NotNull(orderCounts);
            Assert.Equal(5, orderCounts.Count());
            Assert.Contains(orderCounts, x => x.Name == "Alice" && x.Count == 1);
            Assert.Contains(orderCounts, x => x.Name == "Eve" && x.Count == 1);
        }

        [Fact]
        public void GetProductsNeverOrdered_ReturnsCorrectProducts()
        {
            // Arrange
            var products = SampleData.GetProducts();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to get products that were never ordered
            var neverOrdered =
           Assert.Empty(neverOrdered);
        }
        [Fact]
        public void GetMostRecentOrderPerStudent_ReturnsCorrectOrders()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to get the most recent order for each student (if any)
            var mostRecent =

            // Assert
            Assert.NotNull(mostRecent);
            Assert.Equal(5, mostRecent.Count());
            Assert.Contains(mostRecent, x => x.Name == "Eve" && x.OrderId > 0);
        }
        [Fact]
        public void GetTeachersWithMostCourses_ReturnsCorrectTeacher()
        {
            // Arrange
            var teachers = LINQMasteryTests.Models.SampleData.GetTeachers();

            // Act
            // TODO: Write LINQ query to get the teacher(s) with the most courses assigned
            var mostCourses =

            // Assert
            Assert.NotNull(mostCourses);
            Assert.Equal("Dr. Smith", mostCourses.Name);
        }

        [Fact]
        public void GetAverageRatingPerProduct_ReturnsCorrectAverages()
        {
            // Arrange
            var products = LINQMasteryTests.Models.SampleData.GetProducts();
            var reviews = LINQMasteryTests.Models.SampleData.GetReviews();

            // Act
            // TODO: Write LINQ query to get average rating per product
            var avgRatings =

            // Assert
            Assert.NotNull(avgRatings);
            Assert.Equal(5, avgRatings.Count());
            Assert.Contains(avgRatings, x => x.Product == "Book" && Math.Abs(x.AverageRating - 4.5) < 0.01);
        }

        [Fact]
        public void GetProductsWithNoReviews_ReturnsCorrectProducts()
        {
            // Arrange
            var products = LINQMasteryTests.Models.SampleData.GetProducts();
            var reviews = LINQMasteryTests.Models.SampleData.GetReviews();

            // Act
            // TODO: Write LINQ query to get products that have no reviews
            var noReviews =

            // Assert
            Assert.NotNull(noReviews);
            Assert.Empty(noReviews);
        }

        [Fact]
        public void GetTopRatedProduct_ReturnsCorrectProduct()
        {
            // Arrange
            var products = LINQMasteryTests.Models.SampleData.GetProducts();
            var reviews = LINQMasteryTests.Models.SampleData.GetReviews();

            // Act
            // TODO: Write LINQ query to get the product with the highest average rating
            var topRated =

            //var topRated = products.Select(product => new
            //{
            //    Product = product,
            //    AverageRating = reviews.Where(review=>review.ProductId==product.Id).DefaultIfEmpty().Average(r => r == null ? 0 : r.Rating)
            //}).OrderByDescending(prod=>prod.AverageRating).First().Product;

            // Assert
            Assert.NotNull(topRated);
            Assert.Equal("Laptop", topRated.Name);
        }
        [Fact]
        public void GetStudentsWithGPAOver35_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var enrollments = SampleData.GetEnrollments();

            // Act
            // TODO: Write LINQ query to get students with GPA > 3.5 (average grade across all enrollments)
            var highGPA =

            // Assert
            Assert.NotNull(highGPA);
            Assert.All(highGPA, s =>
                Assert.True(enrollments.Where(e => e.StudentId == s.Id).Average(e => e.Grade) > 3.5)
            );
        }

        [Fact]
        public void GetCourseWithMostEnrolledStudents_ReturnsCorrectCourse()
        {
            // Arrange
            var courses = SampleData.GetCourses();
            var enrollments = SampleData.GetEnrollments();

            // Act
            // TODO: Write LINQ query to get the course with the most enrolled students
            var mostEnrolled =

            // Assert
            Assert.NotNull(mostEnrolled);
            Assert.Equal("Calculus", mostEnrolled.Title);
        }

        [Fact]
        public void GetAverageGradePerCourse_ReturnsCorrectAverages()
        {
            // Arrange
            var courses = SampleData.GetCourses();
            var enrollments = SampleData.GetEnrollments();

            // Act
            // TODO: Write LINQ query to get average grade per course
            var avgGrade =

            // Assert
            Assert.NotNull(avgGrade);
            Assert.Equal(4, avgGrade.Count());
            Assert.Contains(avgGrade, x => x.Course == "Calculus" && Math.Abs(x.Average - 3.8) < 0.01);
        }

        [Fact]
        public void GetStudentsNotEnrolledInAnyCourse_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var enrollments = SampleData.GetEnrollments();

            // Act
            // TODO: Write LINQ query to get students not enrolled in any course
            var notEnrolled =

            // Assert
            Assert.NotNull(notEnrolled);
            Assert.Empty(notEnrolled);
        }

        [Fact]
        public void GetDistinctMajors_ReturnsAllUniqueMajors()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get all unique majors
            var majors =

            // Assert
            Assert.NotNull(majors);
            Assert.Equal(3, majors.Count());
            Assert.Contains("Math", majors);
            Assert.Contains("Physics", majors);
            Assert.Contains("Chemistry", majors);
        }

        [Fact]
        public void GetAnyProductWithStockOver100_ReturnsTrue()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            // TODO: Write LINQ query to check if any product has stock over 100
            var anyOver100 =

            // Assert
            Assert.True(anyOver100);
        }

        [Fact]
        public void GetAllStudentsAreAdults_ReturnsTrue()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to check if all students are 18 or older
            var allAdults =

            // Assert
            Assert.True(allAdults);
        }

        [Fact]
        public void GetFirstProductOrderedByEve_ReturnsCorrectProduct()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var products = SampleData.GetProducts();
            var orders = SampleData.GetOrders();

            // Act
            // TODO: Write LINQ query to get the first product ordered by Eve
            var firstProduct =

            // Assert
            Assert.NotNull(firstProduct);
            Assert.Equal("Laptop", firstProduct.Name);
        }

        [Fact]
        public void GetSumOfAllProductStocks_ReturnsTotalStock()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            // TODO: Write LINQ query to get the sum of all product stocks
            var totalStock =

            // Assert
            Assert.Equal(390, totalStock);
        }

        [Fact]
        public void GetLastStudentAlphabetically_ReturnsCorrectStudent()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get the last student alphabetically by name
            var lastStudent =

            // Assert
            Assert.NotNull(lastStudent);
            Assert.Equal("Eve", lastStudent.Name);
        }

        [Fact]
        public void GetProductWithMinPrice_ReturnsCorrectProduct()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            // TODO: Write LINQ query to get the product with the minimum price
            var minProduct =

            // Assert
            Assert.NotNull(minProduct);
            Assert.Equal("Pen", minProduct.Name);
        }

        [Fact]
        public void GetStudentWithLongestName_ReturnsCorrectStudent()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get the student with the longest name
            var longest =

            // Assert
            Assert.NotNull(longest);
            Assert.Equal("Charlie", longest.Name);
        }
    }
}