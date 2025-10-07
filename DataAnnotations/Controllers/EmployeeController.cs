using DataAnnotations.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace DataAnnotations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEnumerable<Employee> employees;
        public EmployeeController()
        {
           employees = new List<Employee> {
                new Employee { Id = 1 , Name = "Vineetha", Age = 21, Email = "vineetha1939@gmail.com", Salary = 90000},
                new Employee { Id = 2 , Name = "Vineela", Age = 21, Email = "vineelajella@gmail.com", Salary = 95000}
            };
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            return Ok(new { message = "Employees successfuly loaded", data = employees });
        }
        [HttpGet("get/{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { message = "Employees successfuly loaded", data = employees.FirstOrDefault(x => x.Id == id) });
        }
        [HttpPost]
        public IActionResult CreateEmployee(Employee emp)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            return Ok(new { Message = "Employee successfully added!" });
        }
    }   
}
