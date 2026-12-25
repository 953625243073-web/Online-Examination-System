
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Models
{
    public class ExamAttempt
    {
        public int Id { get; set; }

        public int ExamId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SubmittedAt { get; set; }

        public int Score { get; set; }

        public Exam? Exam { get; set; }

        public List<StudentAnswer> StudentAnswers { get; set; } = new();
    }
}
