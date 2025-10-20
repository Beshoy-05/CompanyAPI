using Company_Management_Web_API.models;

namespace Company_Management_Web_API.IRepository
{
    public interface IDepartmentServices
    {
        public void Add(Department department);
        public void Delete(int id);
        public IEnumerable<Department> getAll();
        public Department getById(int id);
        public void Update(Department department);

    }
}
