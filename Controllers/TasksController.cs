using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Models;

namespace TaskManagementApi.Controllers{
  [Route("api/[controllers]")]
  [ApiController]
  public class TaskController: ControllerBase
  {
    private readonly AppDbContext_context;
    public TasksController(AppDbContext context)
  {
    _context=context;
  }

  //GET: api/tasks
  [HttpGet]
  public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
  {
      return await _context.Tasks.ToListAsync();
    
  }

  //GET: api/tasks
  [HttpGet("{id}")]
  public async Task<ActionResult<TaskItem>> GetTask(int id)
  {
      var task = await _context.Tasks.FindAsync(id);
      if (task==null)
        return NotFound();
      return task;
    
  }

  [HttpPost]
  public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
  {
      _context.Tasks.Add(task);
      await _context.SaveChangesAsync();
      return CreatedAtAction(nameof(GetTask), new {id= task.Id},task);
    
  }

  //GET: api/tasks
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateTask(int id, TaskItem task)
  {
     if(id != task.Id)
        return BadRequest();
     _context.Entry(task).State = EntityState.Modified;
     await _context.SaveChangesAsync();
     return NoContent();
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteTask(int id)
  {
    var task =await _context.Tasks.FindAsync(id);
    if(task ==null)
      return  NotFound();
    _context.Tasks.Remove(task);
     await _context.SaveChangesAsync();
     return NoContent();
  }
  }
}
