using System.Collections.Generic;
using System.Linq;
using TaskApiJwt.Models;

namespace TaskApiJwt.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem? GetById(int id);
        TaskItem Create(TaskItem item);
        bool Update(TaskItem item);
        bool Delete(int id);
        int NextId();
    }

    public class InMemoryRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();
        public InMemoryRepository()
        {
           
            _tasks.AddRange(new[]
            {
                new TaskItem { Id = 1, Title = "First", Description = "First task", Status = "Pending" },
                new TaskItem { Id = 2, Title = "Second", Description = "Second task", Status = "InProgress" }
            });
        }
        public IEnumerable<TaskItem> GetAll() => _tasks;
        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);
        public TaskItem Create(TaskItem item)
        {
            item.Id = NextId();
            _tasks.Add(item);
            return item;
        }
        public bool Update(TaskItem item)
        {
            var idx = _tasks.FindIndex(t => t.Id == item.Id);
            if (idx == -1) return false;
            _tasks[idx] = item;
            return true;
        }
        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            _tasks.Remove(existing);
            return true;
        }
        public int NextId() => _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
    }
}