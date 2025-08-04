using System;
using System.Linq;
using Xunit;
using LINQMasteryTests.Models;

namespace LINQMasteryTests
{
    public class UnitTest_Answers
    {
        [Fact]
        public void GetAllMathMajors_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();

            // Act
            // TODO: Write LINQ query to get all students whose Major is "Math"
            var mathMajors = students.Where(stu => stu.Major == "Math");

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
            var names = students.OrderBy(stu=>stu.Age).Select(stu=> stu.Name);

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
            var lowStock = products.Where(pr=>pr.Stock<20);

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
            var topSpender = students.Select(stu=>new
            {
                Student=stu,
                totalSpend=orders.Where(o=>o.StudentId==stu.Id)
                            .SelectMany(o=>o.ProductIds)
                           .Join(products,pid=>pid,p=>p.Id,(pid,p)=>p.Price).Sum()
            }).OrderByDescending(i=>i.totalSpend).First().Student;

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
            var mostPopular = products.Select(pr=>new
            {
                Name=pr.Name,
                Count=orders.SelectMany(o=>o.ProductIds).Where(id=>id==pr.Id).Count()
            }).OrderByDescending(pr=>pr.Count).FirstOrDefault();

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
            var noOrders = students.Select(stu => new
            {
                Student = stu,
                totalOrders = orders.Where(o => o.StudentId == stu.Id).Count()
            }).Where(stu => stu.totalOrders == 0);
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
            var avgByCategory = products.GroupBy(pr => pr.Category).Select(g => new
            {
                Category = g.Key,
                AveragePrice = g.Average(x => x.Price)
            });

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
            var orderCounts = students.Select(stu=> new
            {
                Name=stu.Name,
                Count=orders.Where(o=> o.StudentId==stu.Id).Count()
            });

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
            var neverOrdered = products.Where(p => !orders.SelectMany(o => o.ProductIds).Contains(p.Id));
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
            var mostRecent = students.Select(stu => new
            {
                Name = stu.Name,
                OrderId = orders.Where(o => o.StudentId == stu.Id).OrderByDescending(o=>o.OrderDate).FirstOrDefault().Id
             });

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
            var mostCourses = teachers.OrderByDescending(teacher=>teacher.CourseIds.Count()).FirstOrDefault();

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
            var avgRatings = products.Select(product => new
            {
                Product = product.Name,
                AverageRating = reviews.Where(review => review.ProductId == product.Id).Average(review=>review.Rating)
            });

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
            var noReviews = products.Where(p => !reviews.Any(r => r.ProductId == p.Id));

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
            var topRated = products.Select(p => new {
                Product = p,
                AverageRating = reviews.Where(r => r.ProductId == p.Id).DefaultIfEmpty().Average(r => r == null ? 0 : r.Rating)
            }).OrderByDescending(x => x.AverageRating).First().Product;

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
            var highGPA = students.Select(student=> new {
                Student = student,
                AverageGrade = enrollments.Where(enrol => enrol.StudentId == student.Id).Average(en => en.Grade)
                }).Where(stu=>stu.AverageGrade > 3.5).Select(stu=>stu.Student);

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
            var mostEnrolled = courses.Select(course => new
            {
                Course = course,
                EnrollmentCount = enrollments.Count(x => x.CourseId == course.Id)
            }).OrderByDescending(x => x.EnrollmentCount).First().Course;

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
            var avgGrade = courses.Select(course => new
            {
                Course = course.Title,
                Average = enrollments.Where(en => en.CourseId == course.Id).Average(course => course.Grade),
            });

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
            var notEnrolled = students.Select(student => new
            {
                Student = student,
                Enrollment = enrollments.Where(enrollment=>enrollment.StudentId==student.Id)
            }).Where(stu=> stu.Enrollment.Count() == 0);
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
            var majors = students.Select(s => s.Major).Distinct();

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
            var anyOver100 = products.Any(p => p.Stock > 100);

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
            var allAdults = students.All(s => s.Age >= 18);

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
            var eve = students.First(s => s.Name == "Eve");
            var eveOrder = orders.FirstOrDefault(o => o.StudentId == eve.Id);
            var firstProduct = products.FirstOrDefault(p => eveOrder != null && eveOrder.ProductIds.Contains(p.Id));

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
            var totalStock = products.Sum(p => p.Stock);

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
            var lastStudent = students.OrderBy(s => s.Name).Last();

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
            var minProduct = products.OrderBy(p => p.Price).First();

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
            var longest = students.OrderByDescending(s => s.Name.Length).First();

            // Assert
            Assert.NotNull(longest);
            Assert.Equal("Charlie", longest.Name);
        }

        [Fact]
        public void GetStationeryProductsOver10Dollars_ReturnsCorrectProducts()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            var result = products.Where(p => p.Category == "Stationery" && p.Price > 10);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Book", result.First().Name);
        }

        [Fact]
        public void GetProductNamesAndStocks_ReturnsAnonymousProjection()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            var projection = products.Select(p => new { p.Name, p.Stock });

            // Assert
            Assert.NotNull(projection);
            Assert.Contains(projection, x => x.Name == "Pen" && x.Stock == 200);
        }

        [Fact]
        public void GetProductCountPerCategory_ReturnsCorrectCounts()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            var counts = products.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });

            // Assert
            Assert.NotNull(counts);
            Assert.Contains(counts, x => x.Category == "Stationery" && x.Count == 2);
            Assert.Contains(counts, x => x.Category == "Electronics" && x.Count == 2);
            Assert.Contains(counts, x => x.Category == "Accessories" && x.Count == 1);
        }

        [Fact]
        public void GetCommonProductIdsBetweenFirstTwoOrders_ReturnsCorrectIds()
        {
            // Arrange
            var orders = SampleData.GetOrders();

            // Act
            var common = orders[0].ProductIds.Intersect(orders[1].ProductIds);

            // Assert
            Assert.NotNull(common);
            Assert.Empty(common);
        }

        [Fact]
        public void GetAllOrderedProductNames_ReturnsFlattenedList()
        {
            // Arrange
            var products = SampleData.GetProducts();
            var orders = SampleData.GetOrders();

            // Act
            var orderedNames = orders.SelectMany(o => o.ProductIds).Distinct().Join(products, id => id, p => p.Id, (id, p) => p.Name);

            // Assert
            Assert.NotNull(orderedNames);
            Assert.Contains("Book", orderedNames);
            Assert.Contains("Laptop", orderedNames);
            Assert.Equal(5, orderedNames.Count());
        }

        [Fact]
        public void GetMaxStockProduct_ReturnsCorrectProduct()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            var maxStockProduct = products.OrderByDescending(p => p.Stock).First();

            // Assert
            Assert.NotNull(maxStockProduct);
            Assert.Equal("Pen", maxStockProduct.Name);
        }

        [Fact]
        public void AllProductsAreInStock_ReturnsTrue()
        {
            // Arrange
            var products = SampleData.GetProducts();

            // Act
            var allInStock = products.All(p => p.Stock > 0);

            // Assert
            Assert.True(allInStock);
        }

        [Fact]
        public void GetStudentsWhoReviewedEveryProduct_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var products = SampleData.GetProducts();
            var reviews = SampleData.GetReviews();

            // Act
            var allReviewers = students.Where(s => products.All(p => reviews.Any(r => r.ProductId == p.Id && r.StudentId == s.Id)));

            // Assert
            Assert.NotNull(allReviewers);
            Assert.Empty(allReviewers); // No student reviewed every product in sample data
        }

        [Fact]
        public void GetTeachersWithMultipleCourseCategories_ReturnsCorrectTeachers()
        {
            // Arrange
            var teachers = SampleData.GetTeachers();
            var courseCategories = SampleData.GetCourseCategories();

            // Act
            var multiCategoryTeachers = teachers.Where(t => t.CourseIds.Select(cid => courseCategories.FirstOrDefault(cc => cc.CourseId == cid)?.Category).Distinct().Count() > 1);

            // Assert
            Assert.NotNull(multiCategoryTeachers);
            Assert.Single(multiCategoryTeachers);
            Assert.Equal("Dr. Smith", multiCategoryTeachers.First().Name);
        }

        [Fact]
        public void GetProductWithMostUniqueReviewers_ReturnsCorrectProduct()
        {
            // Arrange
            var products = SampleData.GetProducts();
            var reviews = SampleData.GetReviews();

            // Act
            var mostReviewed = products.Select(p => new { Product = p, ReviewerCount = reviews.Where(r => r.ProductId == p.Id).Select(r => r.StudentId).Distinct().Count() })
                .OrderByDescending(x => x.ReviewerCount).First().Product;

            // Assert
            Assert.NotNull(mostReviewed);
            Assert.Equal("Book", mostReviewed.Name);
        }

        [Fact]
        public void GetStudentsWhoNeverReviewedAnyProduct_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var reviews = SampleData.GetReviews();

            // Act
            var neverReviewed = students.Where(s => !reviews.Any(r => r.StudentId == s.Id));

            // Assert
            Assert.NotNull(neverReviewed);
            // Sample data: at least one student has not reviewed
        }

        [Fact]
        public void GetAverageNumberOfProductsPerOrder_ReturnsCorrectAverage()
        {
            // Arrange
            var orders = SampleData.GetOrders();

            // Act
            var avgProducts = orders.Average(o => o.ProductIds.Count);

            // Assert
            Assert.True(avgProducts > 0);
        }

        [Fact]
        public void GetStudentsWhoOrderedAndReviewedSameProduct_ReturnsCorrectStudents()
        {
            // Arrange
            var students = SampleData.GetStudents();
            var orders = SampleData.GetOrders();
            var reviews = SampleData.GetReviews();

            // Act
            var both = students.Where(s => orders.Where(o => o.StudentId == s.Id).SelectMany(o => o.ProductIds).Intersect(reviews.Where(r => r.StudentId == s.Id).Select(r => r.ProductId)).Any());

            // Assert
            Assert.NotNull(both);
        }

        [Fact]
        public void GetProductsWithOnlyFiveStarReviews_ReturnsCorrectProducts()
        {
            // Arrange
            var products = SampleData.GetProducts();
            var reviews = SampleData.GetReviews();

            // Act
            var onlyFiveStars = products.Where(p => reviews.Any(r => r.ProductId == p.Id) && reviews.Where(r => r.ProductId == p.Id).All(r => r.Rating == 5));

            // Assert
            Assert.NotNull(onlyFiveStars);
            Assert.Single(onlyFiveStars);
            Assert.Equal("Laptop", onlyFiveStars.First().Name);
        }
    }
}