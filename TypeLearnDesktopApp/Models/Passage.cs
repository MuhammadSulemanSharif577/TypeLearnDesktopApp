
using System;

namespace TypeLearn.Models
{
    public class Passage
    {
        public int PassageId { get; set; }

        public int CategoryId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string DifficultyLevel { get; set; } = "Beginner";

        public int WordCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public PracticeCategory? Category { get; set; }
    }
}
