
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ResultsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ResultsModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<ExamAttempt> Attempts { get; set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return;

            Attempts = await _context.ExamAttempts
                .Include(a => a.Exam)
                    .ThenInclude(e => e!.Questions)
                .Include(a => a.StudentAnswers)
                    .ThenInclude(sa => sa.Question)
                .Where(a => a.UserId == user.Id &&
                            a.SubmittedAt != null)
                .OrderByDescending(a => a.SubmittedAt)
                .ToListAsync();
        }
    }
}
