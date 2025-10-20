using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;

namespace Company_Management_Web_API.Repository
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly ApplicationDBContext _db;

        public DepartmentServices(ApplicationDBContext db) {
           this._db = db;
        }
        public void Add(Department department)
        {
          _db.departmente.Add(department);
            _db.SaveChanges();

        }

        public void Delete(int id)
        {
           _db.departmente.Remove(getById(id));
            _db.SaveChanges();
        }

        public IEnumerable<Department> getAll()
        {
            return _db.departmente.ToList();
        }

        public Department getById(int id)
        {
          return _db.departmente.FirstOrDefault(d => d.Id == id);
        }

        public void Update(Department department)
        {
            _db.departmente.Update(department);
            _db.SaveChanges();
        }
    }
}
