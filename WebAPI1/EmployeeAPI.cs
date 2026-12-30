using Microsoft.AspNetCore.Mvc;

namespace WebAPI1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeAPI:ControllerBase
    {
        [HttpGet]
        public IEnumerable<Employee> GetEmployees()
        {
            Console.WriteLine("GetEmployees endpoint called.");
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "John Doe", Position = "Software Engineer" },
                new Employee { Id = 2, Name = "Jane Smith", Position = "Project Manager" },
                new Employee { Id = 3, Name = "Alice Johnson", Position = "QA Analyst" }
            };
        }
    }
}
