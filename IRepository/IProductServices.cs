using Company_Management_Web_API.models;

namespace Company_Management_Web_API.IRepository
{
    public interface IProductServices
    {
        public void Add(Product product);
        public void Delete(int id);
        public void DeleteAll();    
        public IEnumerable<Product> getAll();
        public Product getById(int id);
        public void Update(Product product);



    }
}
