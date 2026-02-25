using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoMvc.Models;

namespace TodoMvc.Pages.Todos
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public TodoItem? Item { get; set; }

        public void OnGet(int id)
        {
            Item = TodoRepository.GetById(id);
        }

        public IActionResult OnPost()
        {
            if (Item == null) return NotFound();

            TodoRepository.Delete(Item.Id);
            return RedirectToPage("Index");
        }
    }
}
