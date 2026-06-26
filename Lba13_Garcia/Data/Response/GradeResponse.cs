namespace Lba13_Garcia.Data.Response
{
    public class GradeResponse
    {
        public int IdGrade { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}