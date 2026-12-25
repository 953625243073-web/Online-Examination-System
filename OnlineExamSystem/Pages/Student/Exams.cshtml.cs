
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ExamsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ExamsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Exam> AvailableExams { get; set; } = new();

        public async Task OnGetAsync()
        {
            AvailableExams = await _context.Exams
                .Include(e => e.Questions)
                .Where(e => e.IsPublished)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }
    }
}
