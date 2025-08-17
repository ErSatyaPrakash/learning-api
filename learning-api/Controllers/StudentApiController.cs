using learning_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace learning_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new string[] { "Amit", "Rahul", "Sneha" });
        }

        private readonly StudentDbContext dbContext;

        public StudentApiController(StudentDbContext context)
        {
            dbContext = context;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var data = dbContext.Students.ToList();
            return Ok(data);
        }

        // GET api/studentapi/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = dbContext.Students.Find(id);
            if (student == null) return NotFound();
            return Ok(student);
        }
    }
}
