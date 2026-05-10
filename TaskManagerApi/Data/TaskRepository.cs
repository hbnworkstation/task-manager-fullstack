using TaskManagerApi.Models;

namespace TaskManagerApi.Data;

public static class TaskRepository
{
    public static List<TaskItem> Tasks = new List<TaskItem>
    {
        new TaskItem { Id=1, Title="Fix login bug", Description="Auth issue", Priority="High", DueDate=DateTime.Today.AddDays(2), Status="Open" },
        new TaskItem { Id=2, Title="Update UI", Description="Navbar redesign", Priority="Medium", DueDate=DateTime.Today.AddDays(5), Status="Open" },
        new TaskItem { Id=3, Title="Write tests", Description="Unit tests", Priority="Low", DueDate=DateTime.Today.AddDays(7), Status="Completed" },
        new TaskItem { Id=4, Title="Deploy app", Description="Production deploy", Priority="High", DueDate=DateTime.Today.AddDays(1), Status="Open" },
        new TaskItem { Id=5, Title="Fix API timeout", Description="Performance issue", Priority="High", DueDate=DateTime.Today.AddDays(3), Status="Open" },
        new TaskItem { Id=6, Title="Refactor service", Description="Clean code", Priority="Medium", DueDate=DateTime.Today.AddDays(10), Status="Open" },
        new TaskItem { Id=7, Title="Database schema", Description="Design tables", Priority="Medium", DueDate=DateTime.Today.AddDays(6), Status="Completed" },
        new TaskItem { Id=8, Title="Fix CSS bug", Description="Layout issue", Priority="Low", DueDate=DateTime.Today.AddDays(4), Status="Open" },
        new TaskItem { Id=9, Title="Security audit", Description="Check vulnerabilities", Priority="High", DueDate=DateTime.Today.AddDays(8), Status="Open" },
        new TaskItem { Id=10, Title="Optimize queries", Description="DB tuning", Priority="Medium", DueDate=DateTime.Today.AddDays(9), Status="Open" }
    };
}