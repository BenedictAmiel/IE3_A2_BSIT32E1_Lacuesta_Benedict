using System.Collections.Generic;

namespace IE3_P1.DTO.Enrolments
{
    public class CreateEnrollmentResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }

        public List<SubjectSummary> Subjects { get; set; } = new List<SubjectSummary>();
        public StudentDetails Student { get; set; } = default!;
        public CourseSummary Course { get; set; } = default!;

        public class SubjectSummary
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
        }

        public class StudentDetails
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? Email { get; set; }
            public string? Gender { get; set; }
            public int CourseId { get; set; }
        }

        public class CourseSummary
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
        }
    }
}
