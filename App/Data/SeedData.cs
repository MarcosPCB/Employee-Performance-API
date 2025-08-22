using EPAPI.Helpers;
using EPAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPAPI.Data
{
    public class SeedData
    {
        public static void init(AppDbContext context)
        {
            // Check if any data exists to prevent re-seeding on every run
            if (context.Users.Any() || context.Employees.Any() || context.JobLevels.Any() || context.EvaluationCategories.Any() || context.FrequencyPoints.Any())
            {
                return; // DB has been seeded
            }

            // Job Levels
            var jobLevels = new List<JobLevel>
            {
                new JobLevel { Name = "Intern", Order = 1, TargetScore = 1.0 },
                new JobLevel { Name = "Junior", Order = 2, TargetScore = 2.5 },
                new JobLevel { Name = "Mid", Order = 3, TargetScore = 3.5 },
                new JobLevel { Name = "Senior", Order = 4, TargetScore = 4.5 },
                new JobLevel { Name = "Tech Lead", Order = 5, TargetScore = 5.0 },
                new JobLevel { Name = "Manager", Order = 6, TargetScore = 5.0 },
            };
            context.JobLevels.AddRange(jobLevels);
            context.SaveChanges();

            // Evaluation Categories
            var evaluationCategories = new List<EvaluationCategory>
            {
                new EvaluationCategory { Name = "Teamwork & Collaboration" },
                new EvaluationCategory { Name = "Personal Development" },
                new EvaluationCategory { Name = "Business Insight" },
                new EvaluationCategory { Name = "Technical Quality" },
                new EvaluationCategory { Name = "Leadership / Management" }
            };

            context.EvaluationCategories.AddRange(evaluationCategories);
            context.SaveChanges();

            // Frequency Points
            var frequencyPoints = new List<FrequencyPoint>
            {
                new FrequencyPoint { Name = "Not observed", Value = 0.0 },
                new FrequencyPoint { Name = "Never", Value = 0.0 },
                new FrequencyPoint { Name = "Rarely", Value = 1.0 },
                new FrequencyPoint { Name = "Frequently", Value = 3.0 },
                new FrequencyPoint { Name = "Almost always", Value = 4.0 },
                new FrequencyPoint { Name = "Always", Value = 5.0 }
            };
            context.FrequencyPoints.AddRange(frequencyPoints);
            context.SaveChanges();

            // Career Track Category Weights
            var careerTrackWeights = new List<CareerTrackCategoryWeight>
            {
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Technical Quality").Id, Weight = 0.6 },
                new CareerTrackCategoryWeight { CareerTrackName = "Management", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Technical Quality").Id, Weight = 0.03 },
                new CareerTrackCategoryWeight { CareerTrackName = "Management", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Leadership / Management").Id, Weight = 0.6 },
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Leadership / Management").Id, Weight = 0.03 },
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Teamwork & Collaboration").Id, Weight = 0.1 },
                new CareerTrackCategoryWeight { CareerTrackName = "Management", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Teamwork & Collaboration").Id, Weight = 0.07 },
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Personal Development").Id, Weight = 0.07 },
                new CareerTrackCategoryWeight { CareerTrackName = "Management", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Personal Development").Id, Weight = 0.1 },
                new CareerTrackCategoryWeight { CareerTrackName = "Technical", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Business Insight").Id, Weight = 0.2 },
                new CareerTrackCategoryWeight { CareerTrackName = "Management", EvaluationCategoryId = evaluationCategories.First(c => c.Name == "Business Insight").Id, Weight = 0.2 },
            };

            context.CareerTrackCategoryWeights.AddRange(careerTrackWeights);
            context.SaveChanges();

            // Employees
            var employees = new List<Employee>
            {
                new Employee { FullName = "Alice Brown", Email = "alice.brown@example.com", CompanyTenureMonths = 6, TimeInCurrentRoleMonths = 3, JobLevel = "Intern", CareerTrack = "Technical" },
                new Employee { FullName = "Bob White", Email = "bob.white@example.com", CompanyTenureMonths = 18, TimeInCurrentRoleMonths = 9, JobLevel = "Junior", CareerTrack = "Technical" },
                new Employee { FullName = "Charlie Green", Email = "charlie.green@example.com", CompanyTenureMonths = 30, TimeInCurrentRoleMonths = 15, JobLevel = "Mid", CareerTrack = "Management" },
                new Employee { FullName = "Diana Prince", Email = "diana.prince@example.com", CompanyTenureMonths = 48, TimeInCurrentRoleMonths = 24, JobLevel = "Senior", CareerTrack = "Technical" },
                new Employee { FullName = "Eve Black", Email = "eve.black@example.com", CompanyTenureMonths = 60, TimeInCurrentRoleMonths = 30, JobLevel = "Tech Lead", CareerTrack = "Technical" },
                new Employee { FullName = "Frank Castle", Email = "frank.castle@example.com", CompanyTenureMonths = 72, TimeInCurrentRoleMonths = 36, JobLevel = "Manager", CareerTrack = "Management" }
            };
            context.Employees.AddRange(employees);
            context.SaveChanges();

            // Users
            PasswordHelper.CreatePasswordHash("password", out byte[] hash, out byte[] salt);
            var users = new List<User>
            {
                new User { Username = "manager", Email = "manager@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Manager", EmployeeId = employees[5].Id }, // Link to Frank Castle
                new User { Username = "director", Email = "director@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Director" },
                new User { Username = "hr", Email = "hr@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "HR" },
                new User { Username = "employee", Email = "employee@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Collaborator", EmployeeId = employees[0].Id }, // Link to Alice Brown
                new User { Username = "employee2", Email = "employee2@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Collaborator", EmployeeId = employees[1].Id }, // Link to Bob White
                new User { Username = "employee3", Email = "employee3@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Collaborator", EmployeeId = employees[2].Id }, // Link to Charlie Green
                new User { Username = "employee4", Email = "employee4@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Collaborator", EmployeeId = employees[3].Id }, // Link to Diana Prince
                new User { Username = "employee5", Email = "employee5@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Collaborator", EmployeeId = employees[4].Id }, // Link to Eve Black
                new User { Username = "admin", Email = "admin@example.com", PasswordHash = hash, PasswordSalt = salt, Role = "Admin" }
            };
            context.Users.AddRange(users);
            context.SaveChanges();

            // Performance Reviews and Items
            var reviewItems = new List<PerformanceReviewItem>();

            // Random number generator
            var random = new Random();
            var frequencyNames = new List<string> { "Never", "Rarely", "Frequently", "Almost always", "Always" }; // Exclude "Not observed" for random actual performance

            // Helper to add a review with all categories and random frequencies
            void AddReviewWithAllCategories(Employee employee, DateTime reviewDate)
            {
                var review = new PerformanceReview { EmployeeId = employee.Id, ReviewDate = reviewDate };
                context.PerformanceReviews.Add(review);
                context.SaveChanges(); // Save to get the Review.Id

                foreach (var category in context.EvaluationCategories)
                {
                    string randomFrequency = frequencyNames[random.Next(frequencyNames.Count)];
                    reviewItems.Add(new PerformanceReviewItem
                    {
                        PerformanceReviewId = review.Id,
                        EvaluationCategoryId = category.Id,
                        Frequency = randomFrequency
                    });
                }
            }

            // Alice Brown (Intern)
            AddReviewWithAllCategories(employees[0], DateTime.UtcNow.AddMonths(-6));

            // Bob White (Junior)
            AddReviewWithAllCategories(employees[1], DateTime.UtcNow.AddMonths(-12));
            AddReviewWithAllCategories(employees[1], DateTime.UtcNow.AddMonths(-6));
            AddReviewWithAllCategories(employees[1], DateTime.UtcNow);

            // Charlie Green (Mid)
            AddReviewWithAllCategories(employees[2], DateTime.UtcNow.AddMonths(-24));
            AddReviewWithAllCategories(employees[2], DateTime.UtcNow.AddMonths(-18));
            AddReviewWithAllCategories(employees[2], DateTime.UtcNow.AddMonths(-12));
            AddReviewWithAllCategories(employees[2], DateTime.UtcNow.AddMonths(-6));
            AddReviewWithAllCategories(employees[2], DateTime.UtcNow);

            // Diana Prince (Senior)
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-42));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-36));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-30));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-24));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-18));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-12));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow.AddMonths(-6));
            AddReviewWithAllCategories(employees[3], DateTime.UtcNow);

            // Eve Black (Tech Lead)
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-54));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-48));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-42));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-36));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-30));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-24));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-18));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-12));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow.AddMonths(-6));
            AddReviewWithAllCategories(employees[4], DateTime.UtcNow);

            // Frank Castle (Manager)
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-66));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-60));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-54));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-48));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-42));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-36));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-30));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-24));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-18));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-12));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow.AddMonths(-6));
            AddReviewWithAllCategories(employees[5], DateTime.UtcNow);

            context.PerformanceReviewItems.AddRange(reviewItems);
            context.SaveChanges();
        }
    }
}
