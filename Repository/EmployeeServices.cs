using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;

namespace Company_Management_Web_API.Repository
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly ApplicationDBContext _db;

        public EmployeeServices(ApplicationDBContext db)
        {
            this._db = db;
        }
        public void Add(Employee employee)
        {
            _db.employees.Add(employee);
            _db.SaveChanges();

        }

        public void Delete(int id)
        {
            _db.employees.Remove(getById(id));
            _db.SaveChanges();

        }

        public IEnumerable<Employee> getAll()
        {
            return _db.employees.ToList();
        }

        public Employee getById(int id)
        {
            return _db.employees.FirstOrDefault(d => d.Id == id);
        }
            public void Update(Employee employee)
        {
            _db.employees.Update(employee);
            _db.SaveChanges();
        }
    }
}
