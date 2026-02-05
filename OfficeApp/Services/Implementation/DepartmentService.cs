using Microsoft.IdentityModel.Tokens;
using OfficeApp.Services.Abstraction;

namespace OfficeApp.Services.Implementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();

        }
    }
}
