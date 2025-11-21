using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // ✅ Needed for ToListAsync()
using StudentPortal.web.Data;
using StudentPortal.web.Models;

namespace StudentPortal.web.Controllers
{
    public class StudentController1 : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public StudentController1(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // ---------- ADD STUDENT ----------
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var student = new Models.Entities.Student
                {
                    Id = Guid.NewGuid(),
                    Name = viewModel.Name,
                    Email = viewModel.Email,
                    Phone = viewModel.Phone,
                    Subscribed = viewModel.Subscribed
                };

                await dbContext.Students.AddAsync(student);
                await dbContext.SaveChangesAsync();

                TempData["SuccessMessage"] = "Student added successfully! 🎉";
                return RedirectToAction("List");
            }

            return View(viewModel);
        }

        // ---------- LIST STUDENTS ----------
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var students = await dbContext.Students.ToListAsync();
            return View(students);
        }

        // ---------- EDIT STUDENT ----------
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var student = await dbContext.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound(); // Handle missing record
            }

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Models.Entities.Student viewModel)
        {
            var student = await dbContext.Students.FindAsync(viewModel.Id);
            if (student != null)
            {
                student.Name = viewModel.Name;
                student.Email = viewModel.Email;
                student.Phone = viewModel.Phone;
                student.Subscribed = viewModel.Subscribed;

                await dbContext.SaveChangesAsync();

                TempData["SuccessMessage"] = "Student updated successfully! 🎉";
                return RedirectToAction("List");
            }

            return NotFound();
        }
        // ------DELETE STUDENT--------------
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var student = await dbContext.Students.FindAsync(id);
            if (student != null)
            {
                dbContext.Students.Remove(student);
                await dbContext.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student deleted successfully! 💔";
            }

            return RedirectToAction("List");
        }
    }
}
