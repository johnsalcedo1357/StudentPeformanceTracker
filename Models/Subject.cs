namespace StudentPeformanceTracker.Models
{
    public class Grade(double value = 0)
    {
        public int SubjectID { get; set; }   // Foreign Key
        public double Value { get; set; } = value;
    }
    public class Subject
    {
        public int SubjectID { get; set; }   // Primary Key
        [System.ComponentModel.DataAnnotations.Required]
        public string EDPCode { get; set; } = string.Empty; // e.g., IT101
        public string Name { get; set; } = string.Empty;
        public int Units { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public List<DayOfWeek> Days { get; set; } = new();
    }
    public class StudentSubject
    {
        public int StudentSubjectID { get; set; }   // PK
        public int SubjectID { get; set; }          // FK to Subject
        public Subject Subject { get; set; } = null!; // Navigation property
        private Grade? _grade;
        public double? GradeValue
        {
            get => _grade?.Value ?? 0;  // default to 0
            set
            {
                if (value.HasValue)
                {
                    if (_grade == null)
                        _grade = new Grade(value.Value);
                    else
                        _grade.Value = value.Value;
                }
                else
                {
                    _grade = null;
                }
            }
        }
    }
    public class TeacherSubject
    {
        public int TeacherSubjectID { get; set; }   // PK
        public int SubjectID { get; set; }          // FK to Subject
        public Subject Subject { get; set; } = null!; // Navigation property
    }
}