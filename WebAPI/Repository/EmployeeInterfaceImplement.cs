using Microsoft.EntityFrameworkCore;
using Models;
using WebAPI.Data;

namespace WebAPI.Repository
{
    public class EmployeeInterfaceImplement : EmployeeInterface  
    {
        private readonly sqlcontext _context;

        public EmployeeInterfaceImplement(sqlcontext context)
        {
            _context = context;
        }
        public async Task<List<Employee>> getallemployee()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee> CreateEmployee(Employee employee)
        {
            var getemp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employee.Id);
            if (getemp == null)
            {
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();
            }
            return employee;
        }
        public async Task<Employee> GetEmployeeById(int Id)
        {
            var getemp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == Id);
            if (getemp != null)
            {
                return getemp;
            }
            return null;
        }
    }
}
