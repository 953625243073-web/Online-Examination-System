
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class AttemptModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttemptModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Exam? Exam { get; set; }

        [BindProperty]
        public Dictionary<int, string> Answers { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var alreadyAttempted = await _context.ExamAttempts
                .AnyAsync(a => a.ExamId == id &&
                               a.UserId == user.Id);

            if (alreadyAttempted)
                return RedirectToPage("/Student/Results");

            Exam = await _context.Exams
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id &&
                                          e.IsPublished);

            if (Exam == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id &&
                                          e.IsPublished);

            if (exam == null)
                return NotFound();

            var alreadyAttempted = await _context.ExamAttempts
                .AnyAsync(a => a.ExamId == id &&
                               a.UserId == user.Id);

            if (alreadyAttempted)
                return RedirectToPage("/Student/Results");

            var attempt = new ExamAttempt
            {
                ExamId = exam.Id,
                UserId = user.Id,
                StartedAt = DateTime.UtcNow,
                SubmittedAt = DateTime.UtcNow,
                Score = 0
            };

            foreach (var question in exam.Questions)
            {
                Answers.TryGetValue(question.Id, out var selected);
                selected ??= "";

                bool correct = string.Equals(
                    selected.Trim(),
                    question.CorrectOption.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                int marks = correct ? question.Marks : 0;

                attempt.Score += marks;

                attempt.StudentAnswers.Add(new StudentAnswer
                {
                    QuestionId = question.Id,
                    SelectedOption = selected,
                    IsCorrect = correct,
                    MarksAwarded = marks
                });
            }

            _context.ExamAttempts.Add(attempt);

            await _context.SaveChangesAsync();

            return RedirectToPage("/Student/Results");
        }
    }
}
