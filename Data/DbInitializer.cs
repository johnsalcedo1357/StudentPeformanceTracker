using StudentPeformanceTracker.Data;
using StudentPeformanceTracker.Models;
using StudentPeformanceTracker.Helpers;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Students.Any())
            return;

        var courses = new[]
        {
            new Course { CourseName = Courses.BSIT },
            new Course { CourseName = Courses.BSCS },
            new Course { CourseName = Courses.BSIS }
        };
        context.Courses.AddRange(courses);
        context.SaveChanges();
        var subjects = new[]
        {
            new Subject { EDPCode = "IT101", Name = "Introduction to Information Technology", Units = 3,
                StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(9, 30),
                Days = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday } },
            new Subject { EDPCode = "CS101", Name = "Introduction to Computer Science", Units = 3,
                StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30),
                Days = new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday } },
            new Subject { EDPCode = "IS101", Name = "Introduction to Information Systems", Units = 3,
                StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 30),
                Days = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday } }
        };
        context.Subjects.AddRange(subjects);
        context.SaveChanges();
        var students = new[]
        {
            new Student { FirstName = "Hina", LastName = "Sorasaki", CourseID = SeederHelpers.GetCourse(Courses.BSIT, courses).CourseID, YearLevel = 1, StudentSubjects = new List<StudentSubject>
                {
                    new StudentSubject { Subject = subjects.First(s => s.EDPCode == "IT101") },
                    new StudentSubject { Subject = subjects.First(s => s.EDPCode == "CS101") }
                }
            }
            //,
            // new Student { FirstName = "Hoshino", LastName = "Takanashi" },
            // new Student { FirstName = "Kisaki", LastName = "Ryuuge" },
            // new Student { FirstName = "Arisu", LastName = "Tendou"},
            // new Student { FirstName = "Iroha", LastName = "Natsume"}
        };
        context.Students.AddRange(students);
        context.SaveChanges();
    }
}
