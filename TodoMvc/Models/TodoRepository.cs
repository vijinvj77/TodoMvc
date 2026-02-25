namespace TodoMvc.Models
{
    public class TodoRepository
    {
        private static readonly List<TodoItem> _items = new();
        private static int _nextId = 1;

        public static IEnumerable<TodoItem> GetAll()
        {
            return _items;
        }

        public static TodoItem? GetById(int id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public static void Add(TodoItem item)
        {
            item.Id = _nextId++;
            _items.Add(item);
        }

        public static void Update(TodoItem item)
        {
            var existing = GetById(item.Id);
            if (existing == null) return;

            existing.Title = item.Title;
            existing.Description = item.Description;
            existing.IsDone = item.IsDone;
        }

        public static void Delete(int id)
        {
            var existing = GetById(id);
            if(existing != null)
            {
                _items.Remove(existing);
            }
        }
    }
}
