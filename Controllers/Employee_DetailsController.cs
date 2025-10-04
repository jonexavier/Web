using CRUD_API.DAL;
using CRUD_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class Employee_DetailsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public Employee_DetailsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpDetails>>> GetEmployees()
        {
            //var employees = _context.EmpDetail.Take(5).ToList();
            //return Ok(employees);
            var employees = await _context.EmpDetail.ToListAsync();
            if (employees == null || employees.Count == 0)
            {
                return NotFound("No employees found.");
            }
            return Ok(employees);
        }
    }

}
