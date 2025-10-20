using Company_Management_Web_API.models;

namespace Company_Management_Web_API.IRepository
{
    public interface IEmployeeServices
    {
        public void Add(Employee employee);
        public void Delete(int id);
        public IEnumerable<Employee> getAll();
        public Employee getById(int id);
        public void Update(Employee employee);


    }
}
