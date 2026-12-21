
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TypeLearn.Models;

namespace TypeLearnDesktopApp.Models
{
    [Table("typing_sessions")]
    public class TypingSession
    {
        [Key]
        [Column("session_id")]
        public int SessionId { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("source_type")]
        [MaxLength(30)]
        public string SourceType { get; set; } = "Library";

        [Column("passage_id")]
        public int? PassageId { get; set; }

        [Required]
        [Column("source_name")]
        [MaxLength(255)]
        public string SourceName { get; set; } = string.Empty;

        [Required]
        [Column("passage_title")]
        [MaxLength(255)]
        public string PassageTitle { get; set; } = string.Empty;

        [Required]
        [Column("passage_text")]
        public string PassageText { get; set; } = string.Empty;

        [Column("wpm")]
        public double Wpm { get; set; }

        [Column("accuracy")]
        public double Accuracy { get; set; }

        [Column("error_count")]
        public int ErrorCount { get; set; }

        [Column("correct_characters")]
        public int CorrectCharacters { get; set; }

        [Column("total_characters")]
        public int TotalCharacters { get; set; }

        [Column("duration_seconds")]
        public int DurationSeconds { get; set; }

        [Required]
        [Column("completion_status")]
        [MaxLength(20)]
        public string CompletionStatus { get; set; } = "Incomplete";

        [Column("completed_at")]
        public DateTime? CompletedAt { get; set; }

        public User? User { get; set; }

        public Passage? Passage { get; set; }
    }
}
