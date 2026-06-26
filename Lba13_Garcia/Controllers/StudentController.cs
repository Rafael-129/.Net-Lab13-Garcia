using Lba13_Garcia.Data.Request;
using Lba13_Garcia.Data.Response;
using Lba13_Garcia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lba13_Garcia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Student
        [HttpPost]
        public IActionResult Create([FromBody] StudentRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FirstName))
                return Ok(new { message = "No se enviaron datos" });

            var student = new Student
            {
                Grade_IdGrade = request.Grade_IdGrade,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            var response = new StudentResponse
            {
                IdStudent = student.IdStudent,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Phone = student.Phone,
                Email = student.Email,
                GradeName = _context.Grades
                    .Where(g => g.IdGrade == student.Grade_IdGrade)
                    .Select(g => g.Name)
                    .FirstOrDefault() ?? string.Empty
            };

            return Ok(response);
        }

        // GET: api/Student/search?firstName=&lastName=&email=
        [HttpGet("search")]
        public IActionResult Search(string? firstName, string? lastName, string? email)
        {
            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName) && string.IsNullOrWhiteSpace(email))
                return Ok(new { message = "No se enviaron datos" });

            var students = _context.Students
                .Include(s => s.Grade)
                .Where(s =>
                    (string.IsNullOrWhiteSpace(firstName) || s.FirstName.Contains(firstName)) &&
                    (string.IsNullOrWhiteSpace(lastName) || s.LastName.Contains(lastName)) &&
                    (string.IsNullOrWhiteSpace(email) || s.Email.Contains(email)))
                .OrderByDescending(s => s.LastName)
                .Select(s => new StudentResponse
                {
                    IdStudent = s.IdStudent,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email,
                    GradeName = s.Grade.Name
                })
                .ToList();

            return Ok(students);
        }

        // GET: api/Student/searchByGrade?firstName=&gradeName=
        [HttpGet("searchByGrade")]
        public IActionResult SearchByGrade(string? firstName, string? gradeName)
        {
            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(gradeName))
                return Ok(new { message = "No se enviaron datos" });

            var students = _context.Students
                .Include(s => s.Grade)
                .Where(s =>
                    (string.IsNullOrWhiteSpace(firstName) || s.FirstName.Contains(firstName)) &&
                    (string.IsNullOrWhiteSpace(gradeName) || s.Grade.Name.Contains(gradeName)))
                .OrderByDescending(s => s.Grade.Name)
                .Select(s => new StudentResponse
                {
                    IdStudent = s.IdStudent,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email,
                    GradeName = s.Grade.Name
                })
                .ToList();

            return Ok(students);
        }

        // GET: api/Student/enrolledByCourse?courseName=
        [HttpGet("enrolledByCourse")]
        public IActionResult EnrolledByCourse(string? courseName)
        {
            if (string.IsNullOrWhiteSpace(courseName))
                return Ok(new { message = "No se enviaron datos" });

            var result = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.Course.Name.Contains(courseName) && e.Course.IsActive)
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    Student = new StudentResponse
                    {
                        IdStudent = e.Student.IdStudent,
                        FirstName = e.Student.FirstName,
                        LastName = e.Student.LastName,
                        Phone = e.Student.Phone,
                        Email = e.Student.Email,
                        GradeName = e.Student.Grade.Name
                    },
                    Course = new CourseResponse
                    {
                        IdCourse = e.Course.IdCourse,
                        Name = e.Course.Name,
                        Credit = e.Course.Credit,
                        IsActive = e.Course.IsActive
                    },
                    Enrollment = new
                    {
                        e.IdEnrollment,
                        e.Date
                    }
                })
                .ToList();

            return Ok(result);
        }

        // GET: api/Student/enrolledByGrade?gradeName=
        [HttpGet("enrolledByGrade")]
        public IActionResult EnrolledByGrade(string? gradeName)
        {
            if (string.IsNullOrWhiteSpace(gradeName))
                return Ok(new { message = "No se enviaron datos" });

            var result = _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s.Grade)
                .Include(e => e.Course)
                .Where(e => e.Student.Grade.Name.Contains(gradeName) && e.Course.IsActive)
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .Select(e => new
                {
                    Student = new StudentResponse
                    {
                        IdStudent = e.Student.IdStudent,
                        FirstName = e.Student.FirstName,
                        LastName = e.Student.LastName,
                        Phone = e.Student.Phone,
                        Email = e.Student.Email,
                        GradeName = e.Student.Grade.Name
                    },
                    Course = new CourseResponse
                    {
                        IdCourse = e.Course.IdCourse,
                        Name = e.Course.Name,
                        Credit = e.Course.Credit,
                        IsActive = e.Course.IsActive
                    },
                    Enrollment = new
                    {
                        e.IdEnrollment,
                        e.Date
                    }
                })
                .ToList();

            return Ok(result);
        }
    }
}