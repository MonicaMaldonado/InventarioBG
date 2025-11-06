using Inventario.Data;
using Inventario.Models;
using Inventario.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;   
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            
            var products = await _productRepository.GetProductsAsync();
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);

            if (product == null)
            {
               return NotFound(new { Message = $"Producto con Id {id} no encontrado." });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Product>> PostProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

                return BadRequest(new { Message = "Error de validación de campos.", Errors = errors });
            }

            try
            {
                var newProductId = await _productRepository.CreateProductAsync(product);
                product.Id = newProductId;

                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                return Conflict(new { Message = "Error al crear el producto: el registro ya existe.", Details = ex.Message });
            }
        }

        // POST: api/products/{productId}/stock
        // Endpoint para añadir stock a un producto existente
        [HttpPost("{productId}/stock")]
        public async Task<IActionResult> AddStock(int productId, ProductStock stock)
        {
            if (productId != stock.ProductId)
            {
                return BadRequest("El Id del producto en la URL no coincide con el del cuerpo.");
            }

            try
            {
                var newStockId = await _productRepository.CreateProductStockAsync(stock);
                return Ok(new { Message = "Stock añadido", NewStockId = newStockId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error al añadir stock", Details = ex.Message });
            }
        }

       
        // PUT: api/products/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("El Id de la URL no coincide con el Id del producto.");
            }

            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound(new { Message = $"Producto con Id {id} no encontrado." });
            }

            try
            {
                var success = await _productRepository.UpdateProductAsync(product);
                if (!success)
                {
                   return NotFound(new { Message = "No se pudo actualizar el producto." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error al actualizar el producto.", Details = ex.Message });
            }
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var success = await _productRepository.DeleteProductAsync(id);
                if (!success)
                {
                    return NotFound(new { Message = $"Producto con Id {id} no encontrado." });
                }

                return Ok(new { Message = $"Producto con Id {id} eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return NoContent(); 
            }
        }

    }
}
