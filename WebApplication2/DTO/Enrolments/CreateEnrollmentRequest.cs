using System.ComponentModel.DataAnnotations;

namespace IE3_P1.DTO.Enrolments
{
    public class CreateEnrollmentRequest
    {
        // Student does not exist yet on create; the enrolment creates the Student.
        [Required]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        public string Gender { get; set; } = "DoNotSpecify";

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        public List<int> SubjectIds { get; set; } = new List<int>();
    }
}
