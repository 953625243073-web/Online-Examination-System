using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Pages.Admin.Exams
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [StringLength(150)]
            public string Title { get; set; } = "";

            [Required]
            public string Description { get; set; } = "";

            [Range(1, 300)]
            public int DurationMinutes { get; set; } = 30;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var exam = new Exam
            {
                Title = Input.Title,
                Description = Input.Description,
                DurationMinutes = Input.DurationMinutes,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Exams/AddQuestion",
    new { examId = exam.Id });
        }
    }
}