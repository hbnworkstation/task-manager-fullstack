namespace TaskManagerApi.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "Low"; // Low, Medium, High
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Open"; // Open, Completed
}