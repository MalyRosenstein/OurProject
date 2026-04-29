using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartInventory.DAL;
using smartInventory.Models;

namespace smartInventory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly InventoryContext _context;

        public ProductsController(InventoryContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }


        // post: api/products
        // פונקציה להוספת מוצר חדש למלאי
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }

        //update: api/products/{id}
        // פונקציה לעדכון פרטי מוצר קיים במלאי
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("Product ID mismatch");
            }

            _context.Entry(product).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // delete: api/products/{id}
        // פונקציה למחיקת מוצר מהמלאי
        [HttpDelete("{id}")]            
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Products/search/paper
        // פונקציה לחיפוש מוצר לפי שם
        [HttpGet("search/{name}")]          
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts(string name)
        {
            var products = await _context.Products
                .Where(p => p.Name.Contains(name))
                .ToListAsync();

            if (products.Count == 0)
            {
                return NotFound();
            }

            return products;
        }

        // GET: api/Products/supplier/1
        // פונקציה לקבלת כל המוצרים מספק מסוים
        [HttpGet("supplier/{supplierId}")]         
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsBySupplier(int supplierId)
        {
            var products = await _context.Products
                .Where(p => p.SupplierId == supplierId)
                .ToListAsync();

            if (products.Count == 0)
            {
                return NotFound();
            }

            return products;
        }



    }
}