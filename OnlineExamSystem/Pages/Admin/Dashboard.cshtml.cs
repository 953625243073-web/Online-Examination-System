
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Admin
{
    [Authorize(Roles = "Admin")]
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

        public int TotalExams { get; set; }
        public int PublishedExams { get; set; }
        public int TotalStudents { get; set; }
        public int TotalAttempts { get; set; }

        public async Task OnGetAsync()
        {
            TotalExams = await _context.Exams.CountAsync();

            PublishedExams = await _context.Exams
                .CountAsync(e => e.IsPublished);

            var students = await _userManager
                .GetUsersInRoleAsync("Student");

            TotalStudents = students.Count;

            TotalAttempts = await _context.ExamAttempts.CountAsync();
        }
    }
}
