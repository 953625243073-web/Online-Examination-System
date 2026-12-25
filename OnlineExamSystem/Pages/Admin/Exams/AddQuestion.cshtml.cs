using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Pages.Admin.Exams
{
    [Authorize(Roles = "Admin")]
    public class AddQuestionModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddQuestionModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Exam? Exam { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            public string QuestionText { get; set; } = "";

            [Required]
            public string OptionA { get; set; } = "";

            [Required]
            public string OptionB { get; set; } = "";

            [Required]
            public string OptionC { get; set; } = "";

            [Required]
            public string OptionD { get; set; } = "";

            [Required]
            [RegularExpression("^[ABCD]$",
                ErrorMessage = "Choose A, B, C or D.")]
            public string CorrectOption { get; set; } = "A";

            [Range(1, 100)]
            public int Marks { get; set; } = 1;
        }

        public async Task<IActionResult> OnGetAsync(int examId)
        {
            Exam = await _context.Exams.FindAsync(examId);

            if (Exam == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int examId)
        {
            Exam = await _context.Exams.FindAsync(examId);

            if (Exam == null)
                return NotFound();

            if (!ModelState.IsValid)
                return Page();

            var question = new Question
            {
                ExamId = examId,
                QuestionText = Input.QuestionText,
                OptionA = Input.OptionA,
                OptionB = Input.OptionB,
                OptionC = Input.OptionC,
                OptionD = Input.OptionD,
                CorrectOption = Input.CorrectOption,
                Marks = Input.Marks
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Exams/AddQuestion",
                new { examId = examId });
        }
    }
}