using Lba13_Garcia.Data.Request;
using Lba13_Garcia.Data.Response;
using Lba13_Garcia.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lba13_Garcia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GradeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Grade
        [HttpGet]
        public IActionResult GetAll()
        {
            var grades = _context.Grades
                .Where(g => g.IsActive)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description,
                    IsActive = g.IsActive
                })
                .ToList();

            return Ok(grades);
        }

        // GET: api/Grade/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var grade = _context.Grades
                .Where(g => g.IdGrade == id && g.IsActive)
                .Select(g => new GradeResponse
                {
                    IdGrade = g.IdGrade,
                    Name = g.Name,
                    Description = g.Description,
                    IsActive = g.IsActive
                })
                .FirstOrDefault();

            if (grade == null)
                return NotFound(new { message = "Grade no encontrado" });

            return Ok(grade);
        }

        // POST: api/Grade
        [HttpPost]
        public IActionResult Create([FromBody] GradeRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return Ok(new { message = "No se enviaron datos" });

            var grade = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            var response = new GradeResponse
            {
                IdGrade = grade.IdGrade,
                Name = grade.Name,
                Description = grade.Description,
                IsActive = grade.IsActive
            };

            return Ok(response);
        }

        // PUT: api/Grade/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] GradeRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return Ok(new { message = "No se enviaron datos" });

            var grade = _context.Grades
                .FirstOrDefault(g => g.IdGrade == id && g.IsActive);

            if (grade == null)
                return NotFound(new { message = "Grade no encontrado" });

            grade.Name = request.Name;
            grade.Description = request.Description;
            _context.SaveChanges();

            var response = new GradeResponse
            {
                IdGrade = grade.IdGrade,
                Name = grade.Name,
                Description = grade.Description,
                IsActive = grade.IsActive
            };

            return Ok(response);
        }

        // DELETE: api/Grade/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades
                .FirstOrDefault(g => g.IdGrade == id && g.IsActive);

            if (grade == null)
                return NotFound(new { message = "Grade no encontrado" });

            grade.IsActive = false;
            _context.SaveChanges();

            return Ok(new { message = "Grade eliminado correctamente" });
        }
    }
}