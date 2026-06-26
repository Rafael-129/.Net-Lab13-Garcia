using Lba13_Garcia.Data.Request;
using Lba13_Garcia.Data.Response;
using Lba13_Garcia.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lba13_Garcia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Enrollment
        [HttpPost]
        public IActionResult Create([FromBody] EnrollmentRequest request)
        {
            if (request == null || request.Student_IdStudent == 0 || request.Course_IdCourse == 0)
                return Ok(new { message = "No se enviaron datos" });

            var enrollment = new Enrollment
            {
                Student_IdStudent = request.Student_IdStudent,
                Course_IdCourse = request.Course_IdCourse,
                Date = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            var response = new EnrollmentResponse
            {
                IdEnrollment = enrollment.IdEnrollment,
                Student_IdStudent = enrollment.Student_IdStudent,
                Course_IdCourse = enrollment.Course_IdCourse,
                Date = enrollment.Date
            };

            return Ok(response);
        }

        // GET: api/Enrollment
        [HttpGet]
        public IActionResult GetAll()
        {
            var enrollments = _context.Enrollments
                .Select(e => new EnrollmentResponse
                {
                    IdEnrollment = e.IdEnrollment,
                    Student_IdStudent = e.Student_IdStudent,
                    Course_IdCourse = e.Course_IdCourse,
                    Date = e.Date
                })
                .ToList();

            return Ok(enrollments);
        }
    }
}