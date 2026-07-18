namespace GradeBook.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        public string Title { get; set; }

        // Navigation property - one assignment has many grades
        public ICollection<Grade>? Grades { get; set; }
    }
}