namespace OnlineExamSystem.Models
{
    public class StudentAnswer
    {
        public int Id { get; set; }

        public int ExamAttemptId { get; set; }

        public int QuestionId { get; set; }

        public string SelectedOption { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public int MarksAwarded { get; set; }

        public ExamAttempt? ExamAttempt { get; set; }

        public Question? Question { get; set; }
    }
}
