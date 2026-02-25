using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoMvc.Models;

namespace TodoMvc.Pages.Todos
{
    public class DetailsModel : PageModel
    {
        public TodoItem? Item { get; private set; }

        public void OnGet(int id)
        {
            Item = TodoRepository.GetById(id);
        }
    }
}
