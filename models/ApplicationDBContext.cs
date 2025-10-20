using Microsoft.EntityFrameworkCore;

namespace Company_Management_Web_API.models
{
    public class ApplicationDBContext:DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
          : base(options)
        {
        }
       public DbSet<Department> departmente { get; set; }
       public DbSet<Employee> employees { get; set; }
        public DbSet<Product> products { get; set; }
    }
}
