using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoMvc.Models;

namespace TodoMvc.Pages.Todos
{
    public class IndexModel : PageModel
    {
        public IReadOnlyList<TodoItem> Items { get; private set; } = new List<TodoItem>();

        public void OnGet()
        {
            Items = TodoRepository.GetAll().ToList();
        }
    }
}
