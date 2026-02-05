using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeApp.Services.Abstraction;

namespace OfficeApp.Controllers
{
    public class DepartmentController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IDepartmentService _departmentService;

        public DepartmentController(AppDbContext context, IDepartmentService departmentService)
        {
            _context = context;
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {

            return View(_context.Departments.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }
            else
            {
                _departmentService.AddDepartment(department);

                return RedirectToAction(nameof(Index));

            }
        }

        public IActionResult Edit(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }
            else
            {
                return View(department);
            }
        }
        [HttpPost]
        public IActionResult Edit(int id, Department department)
        {
            if (id != department.Id)
            {
                return BadRequest();
            }
            else if (!_context.Departments.Any(x => x.Id == id))
            {
                return NotFound();
            }
            else
            {
                if (!ModelState.IsValid)
                {
                    return View(department);
                }
                else
                {
                    try
                    {
                        _context.Departments.Update(department);
                        _context.SaveChanges();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        _context.Departments.Update(department);
                        _context.SaveChanges();
                    }
                    return RedirectToAction(nameof(Index));
                }
            }
        }
        public IActionResult Delete(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }
            else
            {
                return View(department);
            }
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var department = _context.Departments.Find(id);
            if (department is not null)
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Details (int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }
            else
            {
                return View(department);
            }
        }
    }
}
