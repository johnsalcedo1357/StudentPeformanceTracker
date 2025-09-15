namespace StudentPeformanceTracker.Models
{
    public enum Courses
    {
        BSIT,
        BSCS,
        BSIS
    }
    public enum Departments
    {
        IT,
        CS,
        IS
    }
    public class Course
    {
        public int CourseID { get; set; }   // Primary Key
        public Courses CourseName { get; set; }
        public Student Students { get; set; } = null!; // Navigation property
    }
    public class Department
    {
        public int DepartmentID { get; set; }   // Primary Key
        public Departments DepartmentName { get; set; }
        public Teacher Teachers { get; set; } = null!; // Navigation property
    }
    public class Student
    {
        public int StudentID { get; set; }   // Primary Key
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
        public int YearLevel { get; set; }
        public int CourseID { get; set; }          // FK to Course
        public Course Course { get; set; } = null!; // Navigation property
        public Student() { }
    }
    public class Teacher
    {
        public int TeacherID { get; set; }   // Primary Key
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<TeacherSubject> TeacherSubjects { get; set; } = new List<TeacherSubject>(); // Navigation property
        public int DepartmentID { get; set; }          // FK to Department
        public Department Department { get; set; } = null!; // Navigation property
        public Teacher() { }
    }
}
