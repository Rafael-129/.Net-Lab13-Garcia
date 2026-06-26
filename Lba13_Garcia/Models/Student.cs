namespace Lba13_Garcia.Models
{
    public class Student
    {
        public int IdStudent { get; set; }
        public int Grade_IdGrade { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public Grade Grade { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}