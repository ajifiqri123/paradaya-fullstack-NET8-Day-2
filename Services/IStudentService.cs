using WebAppMVC.Models;

namespace WebAppMVC.Services
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        List<Student> SearchStudents(string searchTerm, int? minAge, int? maxAge);
        Student GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}