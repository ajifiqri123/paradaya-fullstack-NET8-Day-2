using WebAppMVC.Models;
using WebAppMVC.Data;

namespace WebAppMVC.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
            // Seed data if empty (optional, helps with testing)
            if (!_context.Students.Any())
            {
                _context.Students.AddRange(
                    new Student { Name = "Alice", Email = "alice@example.com", Age = 20 },
                    new Student { Name = "Bob", Email = "bob@example.com", Age = 22 }
                );
                _context.SaveChanges();
            }
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public List<Student> SearchStudents(string searchTerm, int? minAge, int? maxAge)
        {
            var query = _context.Students.AsQueryable();

            // Apply search term filter (search in Name and Email)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                         s.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            // Apply age filters
            if (minAge.HasValue)
            {
                query = query.Where(s => s.Age >= minAge.Value);
            }

            if (maxAge.HasValue)
            {
                query = query.Where(s => s.Age <= maxAge.Value);
            }

            return query.ToList();
        }

        public Student GetStudentById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                throw new KeyNotFoundException($"Student dengan ID {id} tidak ditemukan");

            return student;
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void UpdateStudent(Student student)
        {
            var existingStudent = _context.Students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Email = student.Email;
                existingStudent.Age = student.Age;
                _context.SaveChanges();
            }
        }

        public void DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}