
using Microsoft.AspNetCore.Mvc;
using MyApiProject.Data;
using MyApiProject.Models;
using Microsoft.EntityFrameworkCore;

namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }
        //[HttpGet("{id}")]
        //public async Task<ActionResult<Product>> GetProduct(int id)
        //{
        //    var product = await _context.Products.FindAsync(id);

        //    if (product == null)
        //    {
        //        return NotFound();
        //    }

        //    return product;
        //}
        [HttpPost]
        public async Task<IActionResult> PostProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new { message = "Données invalides, mais requête acceptée", errors = ModelState.Values });
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product); 
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrCreateProduct(int id, Product product)
        {
            // Vérifie si l'ID dans l'URL correspond à celui du corps
            if (id != product.Id)
            {
                return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID du produit." });
            }

            // Recherche du produit dans la base de données
            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                // Si le produit n'existe pas, créer une nouvelle ressource
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Produit créé avec succès.", product });
            }

            // Si le produit existe, mettre à jour ses propriétés
            existingProduct.Name = product.Name;
            existingProduct.Email = product.Email;
            existingProduct.Age = product.Age;

            _context.Entry(existingProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "Une erreur de concurrence s'est produite. Veuillez réessayer." });
            }

            // Retourner 200 OK avec le produit mis à jour
            return Ok(new { message = "Produit mis à jour avec succès.", product = existingProduct });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return Ok(new { message = $"No product found with ID {id}. Nothing to delete." });
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Product with ID {id} has been deleted successfully." });
        }

    }
}
