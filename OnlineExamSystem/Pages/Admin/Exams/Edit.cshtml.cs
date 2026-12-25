
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Pages.Admin.Exams
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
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
            public int DurationMinutes { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var exam = await _context.Exams.FindAsync(id);

            if (exam == null)
                return NotFound();

            Input = new InputModel
            {
                Title = exam.Title,
                Description = exam.Description,
                DurationMinutes = exam.DurationMinutes
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var exam = await _context.Exams.FindAsync(id);

            if (exam == null)
                return NotFound();

            if (!ModelState.IsValid)
                return Page();

            exam.Title = Input.Title;
            exam.Description = Input.Description;
            exam.DurationMinutes = Input.DurationMinutes;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Examination updated successfully.";

            return RedirectToPage("/Admin/Exams/Index");
        }
    }
}
