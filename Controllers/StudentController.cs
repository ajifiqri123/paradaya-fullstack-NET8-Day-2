using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebAppMVC.Models;
using WebAppMVC.Services;

namespace WebAppMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        // Dependency Injection melalui konstruktor
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: Student
        public IActionResult Index(string searchTerm, int? minAge, int? maxAge)
        {
            var students = _studentService.SearchStudents(searchTerm, minAge, maxAge);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.MinAge = minAge;
            ViewBag.MaxAge = maxAge;
            return View(students);
        }

        // GET: Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _studentService.AddStudent(student);
                TempData["SuccessMessage"] = "Data siswa berhasil ditambahkan.";
                return RedirectToAction(nameof(Index)); // Redirect ke daftar siswa
            }
            return View(student);
        }

        // GET: Student/Edit/{id}
        public IActionResult Edit(int id)
        {
            try
            {
                var student = _studentService.GetStudentById(id);
                return View(student);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Data siswa tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Student/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _studentService.UpdateStudent(student);
                TempData["SuccessMessage"] = "Data siswa berhasil diperbarui.";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Student/Delete/{id}
        public IActionResult Delete(int id)
        {
            try
            {
                var student = _studentService.GetStudentById(id);
                return View(student);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Data siswa tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Student/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _studentService.DeleteStudent(id);
            TempData["SuccessMessage"] = "Data siswa berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Student/Details/{id}
        public IActionResult Details(int id)
        {
            try
            {
                var student = _studentService.GetStudentById(id);
                return View(student);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Data siswa tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}