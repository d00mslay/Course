using FinalTask_v10.Server.Schemas;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace FinalTask_v10.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectController : Controller
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly ProjectManagmentContext _context;

        public ProjectController(ILogger<ProjectController> logger, ProjectManagmentContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetProject")]
        public async Task<IEnumerable<Project>> GetProject()
        {
            return await _context.Projects.ToListAsync();
        }

        [HttpPost(Name = "CreateProject")]
        public async Task<IActionResult> CreateProject([FromQuery] string title, [FromQuery] bool isActive)
        {
            string code = GenerateCode();
            var project = new Project { Code = code, Title = title, IsActive = isActive };
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return Ok(new { newcode = $"{code}" });
        }
        [HttpDelete(Name = "DeleteProject")]
        public async Task<IActionResult> DeleteProject([FromQuery] string code)
        {
            Project? project = await _context.Projects.SingleOrDefaultAsync(x => x.Code == code);
            if (project == null)
                return NotFound(new { message = "Project not found!" });
            else
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }
        [HttpPut(Name = "UpdateProject")]
        public async Task<IActionResult> UpdateProject([FromQuery] string code, [FromQuery] string newTitle, [FromQuery] bool newStatus)
        {
            Project? project = await _context.Projects.SingleOrDefaultAsync(x => x.Code == code);
            if (project == null) return NotFound(new { message = "Project not found!" });
            else
            {
                project.Title = newTitle;
                project.IsActive = newStatus;
                await _context.SaveChangesAsync();
                return Ok();
            }
        }

        private string GenerateCode()
        {
            string alph = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm0123456789";
            Random rnd = new Random();
            StringBuilder sb = new StringBuilder(11);
            int i = 0;
            while (i < 11)
            {
                if (i == 3 || i == 7) sb.Append('-');
                else sb.Append(alph[rnd.Next(alph.Length)]);
                i++;
            }
            return sb.ToString();
        }
    }
}
