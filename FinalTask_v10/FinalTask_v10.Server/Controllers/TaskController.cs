using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace FinalTask_v10.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : Controller
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly ProjectManagmentContext _context;

        public TaskController(ILogger<ProjectController> logger, ProjectManagmentContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetTasksByProjectCode")]
        public async Task<IEnumerable<Schemas.Task>> GetTasksByProjectCode([FromQuery] string projectCode) 
        {
            return await _context.Tasks.Where(t => t.ProjectCode == projectCode).ToListAsync();
        }
        
        
        [HttpGet("[action]",Name = "GetTaskById")]
        public async Task<IActionResult> GetTaskById([FromQuery] int taskId)
        {
            Schemas.Task? t = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);
            if (t == null) return NotFound(new { message = "Task not found!" });
            return Ok(t);
        }

        [HttpPost(Name = "AddTask")]
        public async Task<IActionResult> AddTask([FromQuery] string projectCode, [FromQuery] string title, [FromQuery] bool isActive)
        {
            if (await _context.Projects.FirstOrDefaultAsync(p => p.Code == projectCode) == null) return NotFound();

            var newTask = new Schemas.Task {ProjectCode = projectCode, Title = title, IsActive = isActive };
            _context.Tasks.Add(newTask);
            await _context.SaveChangesAsync();
            int id = newTask.Id;
            return Ok(new { newid = id});
        }

        [HttpPut(Name = "UpdateTask")]
        public async Task<IActionResult> UpdateTask([FromQuery] int id, [FromQuery] string newTitle, [FromQuery] bool isActive)
        {
            Schemas.Task? task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound(new { message = "Task not found!" });
            task.Title = newTitle;
            task.IsActive = isActive;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete(Name = "DeleteTask")]
        public async Task<IActionResult> UpdateTask([FromQuery] int id)
        {
            Schemas.Task? task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound(new { message = "Task not found!" });
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
