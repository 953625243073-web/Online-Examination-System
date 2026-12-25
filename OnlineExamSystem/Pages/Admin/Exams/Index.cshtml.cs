
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages.Admin.Exams
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Exam> Exams { get; set; } = new();

        public async Task OnGetAsync()
        {
            Exams = await _context.Exams
                .Include(e => e.Questions)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostTogglePublishAsync(int id)
        {
            var exam = await _context.Exams.FindAsync(id);

            if (exam == null)
                return NotFound();

            exam.IsPublished = !exam.IsPublished;

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var exam = await _context.Exams
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
                return NotFound();

            bool hasAttempts = await _context.ExamAttempts
                .AnyAsync(a => a.ExamId == id);

            if (hasAttempts)
            {
                TempData["ErrorMessage"] =
                    "This examination cannot be deleted because students have already attempted it.";

                return RedirectToPage();
            }

            _context.Questions.RemoveRange(exam.Questions);
            _context.Exams.Remove(exam);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Examination deleted successfully.";

            return RedirectToPage();
        }
    }
}
