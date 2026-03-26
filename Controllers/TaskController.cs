using Microsoft.AspNetCore.Mvc;

namespace knightmoves;

[ApiController]
[Route("/tasks")]
public class TaskController : ControllerBase
{
    private TaskRepository taskRepository;
    public TaskController(TaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    // GET /tasks
    [HttpGet]
    public ActionResult<IEnumerable<Task>> GetTasks()
    {
        var tasks = taskRepository.FindAll();
        return Ok(tasks);
    }

    // GET /tasks/{taskId}
    [HttpGet("{taskId}")]
    public ActionResult<Task> GetTask(int taskId)
    {
        var tasks = taskRepository.FindAll();
        var task = tasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null)
            return NotFound();

        return Ok(task);
    }

    // POST /tasks
    [HttpPost]
    public ActionResult<Task> CreateTask(TaskDto taskDto)
    {
        var task = taskRepository.Create((Status)Int32.Parse(taskDto.Status), taskDto.Description);
        return Ok(task);
    }

    // PUT /tasks/{taskId}
    [HttpPut("{taskId}")]
    public IActionResult UpdateTask(int taskId, TaskDto taskDto)
    {
        var tasks = taskRepository.FindAll();
        var task = tasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null)
            return NotFound();

        task.Status = (Status)Int32.Parse(taskDto.Status);
        task.Description = taskDto.Description;

        return Ok(task);
    }

    // DELETE /tasks/{taskId}
    [HttpDelete("{taskId}")]
    public IActionResult DeleteTask(int taskId)
    {
        var tasks = taskRepository.FindAll();
        var taks = tasks.FirstOrDefault(t => t.Id == taskId);
        if (taks == null)
            return NotFound();

        taskRepository.Delete(taks.Id);
        return Ok();
    }
}
