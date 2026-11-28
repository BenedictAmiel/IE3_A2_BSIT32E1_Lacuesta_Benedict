using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Enrolments;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class EnrollmentsRepository : IEnrollmentsRepository
    {
        private readonly SqliteDbContext _context;

        public EnrollmentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync()
        {
            return await _context.Enrollments
                .Select(e => new GetEnrollmentDetailDTO
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate
                })
                .ToListAsync();
        }

        public async Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return null;

            return new GetEnrollmentDetailDTO
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate
            };
        }

        public async Task<CreateEnrollmentResponse> CreateAsync(CreateEnrollmentRequest dto)
        {
            // Save the new student and the enrollment together in one transaction so either both succeed or neither is saved.
            await using var transaction = await _context.Database.BeginTransactionAsync();

            if (!Enum.TryParse<Gender>(dto.Gender, true, out var parsedGender))
            {
                parsedGender = Gender.DoNotSpecify;
            }

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Gender = parsedGender,
                CourseId = dto.CourseId
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = dto.CourseId,
                EnrollDate = dto.EnrollDate
            };

            if (dto.SubjectIds != null && dto.SubjectIds.Count > 0)
            {
                enrollment.Subjects = await _context.Subjects
                    .Where(s => dto.SubjectIds.Contains(s.Id))
                    .ToListAsync();
            }

            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            var course = await _context.Courses.FindAsync(enrollment.CourseId);
            var subjectSummaries = new List<CreateEnrollmentResponse.SubjectSummary>();
            foreach (var subject in enrollment.Subjects)
            {
                subjectSummaries.Add(new CreateEnrollmentResponse.SubjectSummary
                {
                    Id = subject.Id,
                    Name = subject.Name
                });
            }

            string courseName = "";
            if (course != null)
            {
                courseName = course.Title;
            }

            return new CreateEnrollmentResponse
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Subjects = subjectSummaries,
                Student = new CreateEnrollmentResponse.StudentDetails
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Gender = student.Gender.ToString(),
                    CourseId = student.CourseId
                },
                Course = new CreateEnrollmentResponse.CourseSummary
                {
                    Id = enrollment.CourseId,
                    Name = courseName
                }
            };
        }

        public async Task UpdateAsync(int id, UpdateEnrollmentRequest dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            if (dto.StudentId.HasValue) enrollment.StudentId = dto.StudentId.Value;
            if (dto.CourseId.HasValue) enrollment.CourseId = dto.CourseId.Value;
            if (dto.EnrollDate.HasValue) enrollment.EnrollDate = dto.EnrollDate.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Subjects)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            // Detach linked subjects before deleting the enrollment.
            enrollment.Subjects.Clear();
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}
