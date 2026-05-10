using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service = new TaskService();

    [HttpGet]
    public IActionResult GetTasks(
        string? status,
        string? priority,
        string? search,
        DateTime? startDate,
        DateTime? endDate,
        string? sortBy,
        string? order)
    {
        var result = _service.GetTasks(
            status, priority, search,
            startDate, endDate,
            sortBy, order);

        return Ok(result);
    }
}