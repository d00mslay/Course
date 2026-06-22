using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace FinalTask_v10.Server.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly ILogger<PlanController> _logger;
        private readonly ProjectManagmentContext _context;

        public PlanController(ILogger<PlanController> logger, ProjectManagmentContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetPlans")]
        public async Task<IEnumerable<Plan>> GetPlans([FromQuery] string mode, [FromQuery] string date)
        {
            switch (mode)
            {
                case "month":
                    {
                        DateOnly dt;
                        if (!DateOnly.TryParse(date, out dt)) return [];
                        return await _context.Plans.Where(plan => plan.CompletionDate.Year == dt.Year && plan.CompletionDate.Month == dt.Month).ToListAsync();
                    }
                case "day":
                    {
                        DateOnly dt;
                        if (!DateOnly.TryParse(date, out dt)) return [];
                        return await _context.Plans.Where(plan => plan.CompletionDate == dt).ToListAsync();
                    }
                default:
                    { return await _context.Plans.ToListAsync(); }
            }
        }

        [HttpPost(Name = "AddPlan")]
        public async Task<IActionResult> AddPlan([FromQuery] int taskId, [FromQuery] int employeeId,
            [FromQuery] string completionDate, [FromQuery] short timeAmount, [FromQuery] string description)
        {
            Schemas.Task? task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null) return NotFound();

            Employee? emp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employeeId);
            if (emp == null) return NotFound();

            DateOnly dt;
            if (!DateOnly.TryParse(completionDate, out dt)) return BadRequest();

            if (timeAmount < 1 || timeAmount > 24) return BadRequest();

            var plan = new Plan {
                TaskId = taskId,
                EmployeeId = employeeId,
                CompletionDate = dt,
                TimeAmount = timeAmount,
                Description = description
            };
            await _context.Plans.AddAsync(plan);

            _context.SaveChanges();
            return Ok();
        }
        [HttpDelete(Name = "DeletePlan")]
        public async Task<IActionResult> DeletePlan([FromQuery] int id)
        {
            Plan? plan = await _context.Plans.SingleOrDefaultAsync(p => p.Id == id);
            if (plan == null) return NotFound();
            _context.Plans.Remove(plan);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut(Name = "UpdatePlan")]
        public async Task<IActionResult> UpdatePlan([FromQuery] int id,
            [FromQuery] int taskId, [FromQuery] short newTimeAmount, [FromQuery] string newDescription)
        {
            Plan? plan = _context.Plans.SingleOrDefault(p => p.Id == id);
            if (plan == null) return NotFound();
            plan.TaskId = taskId;
            plan.TimeAmount = newTimeAmount;
            plan.Description = newDescription;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
