using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementSystem.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsApiController : ControllerBase
    {
        private readonly StudentsDbContext _context;

        public StudentsApiController(StudentsDbContext context)
        {
            _context = context;
        }

        // ✅ Get all students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.Students.ToListAsync();
        }

        // ✅ Get student by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return student;
        }

        // ✅ Create new student
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, student);
        }

        // ✅ Update student by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            if (id != student.StudentId)
                return BadRequest();

            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Students.Any(s => s.StudentId == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // ✅ Delete student by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ Count of male students
        [HttpGet("malecount")]
        public async Task<ActionResult<int>> GetMaleCount()
        {
            return await _context.Students.CountAsync(s => s.Gender == "Male");
        }

        // ✅ Count of female students
        [HttpGet("femalecount")]
        public async Task<ActionResult<int>> GetFemaleCount()
        {
            return await _context.Students.CountAsync(s => s.Gender == "Female");
        }

        // ✅ Upcoming birthdays
        [HttpGet("upcomingbirthdays")]
        public async Task<ActionResult<List<dynamic>>> GetUpcomingBirthdays()
        {
            var today = DateTime.Today;
            var list = await _context.Students
                .Where(s => s.DateOfBirth.HasValue && s.DateOfBirth.Value.Month == today.Month && s.DateOfBirth.Value.Day >= today.Day)
                .Select(s => new { s.FullName, Date = s.DateOfBirth.Value })
                .OrderBy(s => s.Date)
                .ToListAsync();
            return Ok(list);
        }

        // ✅ Total student count
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalStudentCount()
        {
            return await _context.Students.CountAsync();
        }
    }
}
