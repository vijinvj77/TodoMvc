using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoMvc.Models;

namespace TodoMvc.Pages.Todos
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public TodoItem Item { get; set; } = new();

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            TodoRepository.Add(Item);
            return RedirectToPage("Index");
        }
    }
}
