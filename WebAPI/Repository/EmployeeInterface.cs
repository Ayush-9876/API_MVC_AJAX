using Models;

namespace WebAPI.Repository
{
    public interface EmployeeInterface
    {
        Task<List<Employee>> getallemployee();
        Task<Employee> CreateEmployee(Employee employee);
        Task<Employee> GetEmployeeById(int Id);
    }
}
