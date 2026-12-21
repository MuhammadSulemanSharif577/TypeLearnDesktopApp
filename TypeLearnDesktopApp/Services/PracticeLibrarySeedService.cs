
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TypeLearn.Models;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Services
{
    public class PracticeLibrarySeedService
    {
        public async Task SeedAsync(AppDbContext context)
        {
            // Add categories if they do not already exist.
            string[] categoryNames =
            {
                "General Knowledge",
                "Computer and Technology",
                "Education and Science",
                "English and Literature",
                "Business and Professional Writing"
            };

            foreach (string name in categoryNames)
            {
                bool exists = await context.PracticeCategories
                    .AnyAsync(c => c.CategoryName == name);

                if (!exists)
                {
                    context.PracticeCategories.Add(new PracticeCategory
                    {
                        CategoryName = name,
                        Description = $"Typing passages about {name}."
                    });
                }
            }

            await context.SaveChangesAsync();

            // Retrieve categories for linking passages.
            var categories = await context.PracticeCategories
                .ToDictionaryAsync(c => c.CategoryName, c => c.CategoryId);

            // Sample passages.
            var samplePassages = new List<(string Category, string Title,
                string Difficulty, string Content)>
            {
                (
                    "General Knowledge",
                    "The Importance of Knowledge",
                    "Beginner",
                    "Knowledge helps people understand the world around them. " +
                    "It allows us to make better decisions and solve everyday problems."
                ),
                (
                    "General Knowledge",
                    "The Changing World",
                    "Intermediate",
                    "The world continues to change through discoveries, innovation, " +
                    "and communication. People must develop new skills to adapt to " +
                    "these changes and contribute to society."
                ),
                (
                    "Computer and Technology",
                    "Introduction to Computers",
                    "Beginner",
                    "Computers are electronic devices that process information. " +
                    "They help people perform calculations, create documents, " +
                    "communicate, and store important data."
                ),
                (
                    "Computer and Technology",
                    "Technology in Modern Life",
                    "Intermediate",
                    "Modern technology has transformed communication, education, " +
                    "healthcare, and business. Digital systems allow people to share " +
                    "information quickly and complete tasks more efficiently."
                ),
                (
                    "Education and Science",
                    "Learning Every Day",
                    "Beginner",
                    "Learning is an important part of personal growth. Students " +
                    "develop knowledge and skills through reading, practice, " +
                    "observation, and experience."
                ),
                (
                    "Education and Science",
                    "The Scientific Method",
                    "Advanced",
                    "Scientific research depends on observation, experimentation, " +
                    "and careful analysis. Researchers collect evidence, evaluate " +
                    "results, and develop explanations that can be tested."
                ),
                (
                    "English and Literature",
                    "The Power of Reading",
                    "Beginner",
                    "Reading improves vocabulary and communication skills. " +
                    "It also develops imagination and helps readers understand " +
                    "different ideas and experiences."
                ),
                (
                    "English and Literature",
                    "Effective Communication",
                    "Intermediate",
                    "Effective communication requires clear language, careful " +
                    "listening, and thoughtful expression. Strong communication " +
                    "skills help people share ideas and build relationships."
                ),
                (
                    "Business and Professional Writing",
                    "Professional Communication",
                    "Beginner",
                    "Professional communication should be clear, respectful, " +
                    "and organized. A well-written message helps colleagues " +
                    "understand information and complete their work."
                ),
                (
                    "Business and Professional Writing",
                    "Workplace Productivity",
                    "Advanced",
                    "Workplace productivity improves when employees establish " +
                    "priorities, manage their time, and communicate effectively. " +
                    "Organized teams can coordinate responsibilities and achieve " +
                    "their objectives more efficiently."
                )
            };

            foreach (var item in samplePassages)
            {
                bool exists = await context.Passages
                    .AnyAsync(p => p.Title == item.Title);

                if (exists)
                    continue;

                string content = item.Content;

                context.Passages.Add(new Passage
                {
                    CategoryId = categories[item.Category],
                    Title = item.Title,
                    Content = content,
                    DifficultyLevel = item.Difficulty,
                    WordCount = Regex.Split(
                        content.Trim(), @"\s+").Length,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
