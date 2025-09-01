//This is a controller class for student management, we dont need and Views as i is a API Project 
using Microsoft.AspNetCore.Mvc; // for ApiController and ControllerBase
using Microsoft.EntityFrameworkCore;

// using StudentManagementAPI.Models; // for AppDbContext
// using StudentManagementAPI.Data; // for AppDbContext
using StudentManagementAPI.Data;
using StudentManagementAPI.Models; // Ensure this is the namespace where AppDbContext is defined
namespace StudentManagementAPI.Controllers
{//namespace for the controller
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase //base class for API controllers is providing default behavior
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.Students.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id) // returning a student by id
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        //for using to api/Students
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest();
            }

            _context.Students.Add(student); // ✅ track with EF Core
            await _context.SaveChangesAsync(); // ✅ save to DB

            return CreatedAtAction(nameof(GetStudentById), new { id = student.id }, student);
        }

    }
}