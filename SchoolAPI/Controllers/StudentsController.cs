using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DAL;
using SchoolAPI.Models;

namespace SchoolAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repo;

        public StudentsController(IStudentRepository repo) => _repo = repo;

        // GET api/students  — Students & Teachers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _repo.GetAllAsync();
            return Ok(students);
        }

        // GET api/students/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid ID.");
            var student = await _repo.GetByIdAsync(id);
            return student is null ? NotFound() : Ok(student);
        }

        // POST api/students  — Teachers only
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Create([FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
                return BadRequest("Name is required.");

            var newId = await _repo.CreateAsync(student);
            student.StudentId = newId;
            return CreatedAtAction(nameof(GetById), new { id = newId }, student);
        }

        // PUT api/students/5  — Teachers only
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Update(int id, [FromBody] Student student)
        {
            if (id != student.StudentId) return BadRequest("ID mismatch.");
            var updated = await _repo.UpdateAsync(student);
            return updated ? NoContent() : NotFound();
        }

        // DELETE api/students/5  — Teachers only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}