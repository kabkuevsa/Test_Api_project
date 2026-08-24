using FirstWebApi.Data;
using FirstWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FirstWebApi.DTOs;

namespace FirstWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }



        [HttpGet]
        public ActionResult<List<ProductDto>> Get()
        {
           var product = _context.Products.Select(x => new ProductDto()
           {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
           }).ToList();

            return Ok(product);
        }



        [HttpGet("{id}")]
        public ActionResult<ProductDto> GetById(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

            return Ok(productDto);
        }
           
        



        [HttpPost]
        public ActionResult<ProductDto> Create(CreateProductDto dto)
        {
            var newProduct = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            _context.Products.Add(newProduct);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, new ProductDto
            {
                Id = newProduct.Id,
                Name = newProduct.Name,
                Price = newProduct.Price,
            });
        }



        [HttpPut("{id}")]
        public ActionResult<ProductDto> Update(int id, UpdateProductDto updateProduct)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();


            product.Name = updateProduct.Name;
            product.Price = updateProduct.Price;

            _context.SaveChanges();
            return Ok(new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            });

        }


        

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return NoContent();
        }



        

        [HttpGet("test-DTO")]
        public ActionResult<List<ProductDto>> Short()
        {
            var products = _context.Products.Select(x => new ProductDto()
            {
                Name = x.Name,
                Price = x.Price
            }).ToList();
            
            return Ok(products);
        }
        
    }
}
