using TaskManagerApi.Data;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class TaskService
{
    public List<TaskItem> GetTasks(
        string? status,
        string? priority,
        string? search,
        DateTime? startDate,
        DateTime? endDate,
        string? sortBy,
        string? order)
    {
        var query = TaskRepository.Tasks.AsQueryable();

        // 🔍 FILTERING
        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(priority))
            query = query.Where(t => t.Priority == priority);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(t =>
                t.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

        if (startDate.HasValue)
            query = query.Where(t => t.DueDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(t => t.DueDate <= endDate);

        // 🔃 SORTING
        query = (sortBy, order) switch
        {
            ("dueDate", "desc") => query.OrderByDescending(t => t.DueDate),
            ("dueDate", _) => query.OrderBy(t => t.DueDate),

            ("priority", "desc") => query.OrderByDescending(t => t.Priority),
            ("priority", _) => query.OrderBy(t => t.Priority),

            ("title", "desc") => query.OrderByDescending(t => t.Title),
            ("title", _) => query.OrderBy(t => t.Title),

            _ => query.OrderBy(t => t.Id)
        };

        return query.ToList();
    }
}