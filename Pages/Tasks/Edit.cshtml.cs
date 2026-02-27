using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManagerApp.Models;

namespace TaskManagerApp.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TaskItem? TaskItem { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            TaskItem = await _context.Tasks.FindAsync(id);

            if (TaskItem == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || TaskItem == null)
                return Page();

            _context.Attach(TaskItem).State =
                Microsoft.EntityFrameworkCore.EntityState.Modified;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}