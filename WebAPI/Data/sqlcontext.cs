using Microsoft.EntityFrameworkCore;
using Models;
namespace WebAPI.Data
{
    public class sqlcontext : DbContext
    {
        public sqlcontext(DbContextOptions<sqlcontext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
    }
}
