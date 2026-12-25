
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public string StudentName { get; set; } = "";
        public int AvailableExams { get; set; }
        public int CompletedExams { get; set; }
        public int TotalScore { get; set; }

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return;

            StudentName = user.FullName;

            AvailableExams = await _context.Exams
                .CountAsync(e => e.IsPublished);

            var attempts = await _context.ExamAttempts
                .Where(a => a.UserId == user.Id &&
                            a.SubmittedAt != null)
                .ToListAsync();

            CompletedExams = attempts.Count;
            TotalScore = attempts.Sum(a => a.Score);
        }
    }
}
