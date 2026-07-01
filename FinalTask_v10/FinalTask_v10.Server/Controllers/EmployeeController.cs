using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
namespace FinalTask_v10.Server.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly ProjectManagmentContext _context;

        public EmployeeController(ILogger<EmployeeController> logger, ProjectManagmentContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetEmployeeHours")]
        public async Task<IActionResult> GetEmployeeHours([FromQuery] int id, [FromQuery] string completionDate)
        {
            DateOnly dt;
            if (!DateOnly.TryParse(completionDate, out dt)) return BadRequest();
            Employee? employee = await _context.Employees
                .FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null) return NotFound(new{ message = "Employee not found" });

            int sum = await _context.Employees
                .Where(e => e.Id == id)
                .SelectMany(e => e.Plans)
                .Where(p => p.CompletionDate == dt)
                .SumAsync(p => p.TimeAmount);
            return Ok(new { total = sum });
        }
    }
}
