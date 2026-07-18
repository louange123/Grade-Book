namespace GradeBook.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        // Navigation property - one student has many grades
        public ICollection<Grade>? Grades { get; set; }
    }
}