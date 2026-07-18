using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GradeBook.Models;
using GradeBook.Data;

namespace GradeBook.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly GradeBookContext _context;

        public GradesController(GradeBookContext context)
        {
            _context = context;
        }

        // GET: api/grades
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Grade>>> GetGrades()
        {
            return await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Assignment)
                .ToListAsync();
        }

        // GET: api/grades/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Grade>> GetGrade(int id)
        {
            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Assignment)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (grade == null)
            {
                return NotFound();
            }

            return grade;
        }

        // POST: api/grades
        [HttpPost]
        public async Task<ActionResult<Grade>> PostGrade(Grade grade)
        {
            // Verify Student exists
            var student = await _context.Students.FindAsync(grade.StudentId);
            if (student == null)
            {
                return BadRequest($"Student with ID {grade.StudentId} does not exist.");
            }

            // Verify Assignment exists
            var assignment = await _context.Assignments.FindAsync(grade.AssignmentId);
            if (assignment == null)
            {
                return BadRequest($"Assignment with ID {grade.AssignmentId} does not exist.");
            }

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGrade), new { id = grade.Id }, grade);
        }

        // PUT: api/grades/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGrade(int id, Grade grade)
        {
            if (id != grade.Id)
            {
                return BadRequest();
            }

            // Verify Student exists
            var student = await _context.Students.FindAsync(grade.StudentId);
            if (student == null)
            {
                return BadRequest($"Student with ID {grade.StudentId} does not exist.");
            }

            // Verify Assignment exists
            var assignment = await _context.Assignments.FindAsync(grade.AssignmentId);
            if (assignment == null)
            {
                return BadRequest($"Assignment with ID {grade.AssignmentId} does not exist.");
            }

            _context.Entry(grade).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GradeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/grades/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGrade(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade == null)
            {
                return NotFound();
            }

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool GradeExists(int id)
        {
            return _context.Grades.Any(e => e.Id == id);
        }
    }
}