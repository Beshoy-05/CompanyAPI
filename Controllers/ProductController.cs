using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;
using Microsoft.AspNetCore.Mvc;

namespace Company_Management_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _product;

        public ProductController(IProductServices product)
        {
            _product = product;
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            try
            {
                if (product == null)
                    return BadRequest("Product data is required.");

                _product.Add(product);
                return Ok(new { message = "Product added successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            try
            {
                var products = _product.getAll();
                if (products == null || !products.Any())
                    return NotFound("No products found.");

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving products: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            try
            {
                var product = _product.getById(id);
                if (product == null)
                    return NotFound($"Product with ID {id} not found.");

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving product: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                var product = _product.getById(id);
                if (product == null)
                    return NotFound($"Product with ID {id} not found.");

                _product.Delete(id);
                return Ok(new { message = "Product deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting product: {ex.Message}");
            }
        }
        [HttpDelete]
        public IActionResult DeleteAllProducts()
        {
            try
            {
                _product.DeleteAll();
                return Ok(new { message = "All products deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting products: {ex.Message}");
            }
        }

        [HttpPut]
        public IActionResult UpdateProduct(Product product)
        {
            try
            {
                if (product == null)
                    return BadRequest("Product data is required.");

                var existing = _product.getById(product.Id);
                if (existing == null)
                    return NotFound($"Product with ID {product.Id} not found.");

                _product.Update(product);
                return Ok(new { message = "Product updated successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating product: {ex.Message}");
            }
        }
    }
}
