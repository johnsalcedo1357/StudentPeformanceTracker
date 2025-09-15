using System;
using System.Collections.Generic;
using System.Linq;
using StudentPeformanceTracker.Models;

namespace StudentPeformanceTracker.Helpers
{
    public static class SeederHelpers
    {
        // Pick a course by enum from an array of courses
        public static Course GetCourse(Courses courseEnum, Course[] courses) =>
            courses.First(c => c.CourseName == courseEnum);

        // Pick a subject by EDPCode from an array of subjects
        public static Subject GetSubject(string edpCode, Subject[] subjects) =>
            subjects.First(s => s.EDPCode == edpCode);
    }
}