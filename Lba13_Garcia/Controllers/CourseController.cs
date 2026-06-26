using Lba13_Garcia.Data.Request;
using Lba13_Garcia.Data.Response;
using Lba13_Garcia.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lba13_Garcia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Course
        [HttpGet]
        public IActionResult GetAll()
        {
            var courses = _context.Courses
                .Where(c => c.IsActive)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit,
                    IsActive = c.IsActive
                })
                .ToList();

            return Ok(courses);
        }

        // GET: api/Course/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _context.Courses
                .Where(c => c.IdCourse == id && c.IsActive)
                .Select(c => new CourseResponse
                {
                    IdCourse = c.IdCourse,
                    Name = c.Name,
                    Credit = c.Credit,
                    IsActive = c.IsActive
                })
                .FirstOrDefault();

            if (course == null)
                return NotFound(new { message = "Course no encontrado" });

            return Ok(course);
        }

        // POST: api/Course
        [HttpPost]
        public IActionResult Create([FromBody] CourseRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return Ok(new { message = "No se enviaron datos" });

            var course = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                IsActive = true
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            var response = new CourseResponse
            {
                IdCourse = course.IdCourse,
                Name = course.Name,
                Credit = course.Credit,
                IsActive = course.IsActive
            };

            return Ok(response);
        }

        // PUT: api/Course/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CourseRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return Ok(new { message = "No se enviaron datos" });

            var course = _context.Courses
                .FirstOrDefault(c => c.IdCourse == id && c.IsActive);

            if (course == null)
                return NotFound(new { message = "Course no encontrado" });

            course.Name = request.Name;
            course.Credit = request.Credit;
            _context.SaveChanges();

            var response = new CourseResponse
            {
                IdCourse = course.IdCourse,
                Name = course.Name,
                Credit = course.Credit,
                IsActive = course.IsActive
            };

            return Ok(response);
        }

        // DELETE: api/Course/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.IdCourse == id && c.IsActive);

            if (course == null)
                return NotFound(new { message = "Course no encontrado" });

            course.IsActive = false;
            _context.SaveChanges();

            return Ok(new { message = "Course eliminado correctamente" });
        }
    }
}