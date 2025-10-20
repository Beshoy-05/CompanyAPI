using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;

namespace Company_Management_Web_API.Repository
{
    public class ProductServices : IProductServices
    {
        private readonly ApplicationDBContext _db;

        public ProductServices(ApplicationDBContext db)
        {
            this._db = db;
        }
        public void Add(Product product)
        {
            _db.products.Add(product);
            _db.SaveChanges();

        }

        public void Delete(int id)
        {
            _db.products.Remove(getById(id));
            _db.SaveChanges();
        }

        public void DeleteAll()
        {

            _db.products.RemoveRange(_db.products);
            _db.SaveChanges();
        }

        public IEnumerable<Product> getAll()
        {
            return _db.products.ToList();
        }

        public Product getById(int id)
        {
            return _db.products.FirstOrDefault(d => d.Id == id);
        }

        public void Update(Product product)
        {
            var existingProduct = getById(product.Id);

            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;

                _db.SaveChanges();
            }
        }

    }
}
