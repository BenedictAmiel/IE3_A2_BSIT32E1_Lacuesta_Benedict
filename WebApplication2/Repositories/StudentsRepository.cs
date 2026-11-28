using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Students;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly SqliteDbContext _context;

        public StudentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentResponse>> GetAllAsync()
        {
            return await _context.Students
                .Select(s => new StudentResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Gender = s.Gender.ToString(),
                    CourseId = s.CourseId
                })
                .ToListAsync();
        }

        public async Task<StudentResponse?> GetByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return null;

            return new StudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Gender = student.Gender.ToString(),
                CourseId = student.CourseId
            };
        }

        // Student creation is intentionally omitted here; students can only be created via EnrollmentsRepository.

        public async Task UpdateAsync(int id, UpdateStudentRequest dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            if (dto.Name != null) student.Name = dto.Name;
            if (dto.Email != null) student.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.Gender) && Enum.TryParse<Gender>(dto.Gender, true, out var parsedGender))
            {
                student.Gender = parsedGender;
            }
            if (dto.CourseId.HasValue) student.CourseId = dto.CourseId.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            // Detach subjects from any enrollments belonging to this student before deleting,
            // so SQLite does not fail on the Subjects.EnrollmentId foreign key.
            var enrollments = await _context.Enrollments
                .Include(e => e.Subjects)
                .Where(e => e.StudentId == id)
                .ToListAsync();

            foreach (var enrollment in enrollments)
            {
                enrollment.Subjects.Clear();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
