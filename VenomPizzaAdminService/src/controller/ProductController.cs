using Microsoft.AspNetCore.Mvc;
using VenomPizzaAdminService.attribute;
using VenomPizzaAdminService.models;
using VenomPizzaAdminService.services;

namespace VenomPizzaAdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : Controller
{
     private readonly ILogger<ProductController> _logger;
     private readonly IProductService _productService;

     public ProductController(ILogger<ProductController> logger, IProductService productService)
     {
          _logger = logger;
          _productService = productService;
     }

     [ValidateUserId]
     [CheckAdminRole]
     [HttpPost]
     public async Task<IActionResult> AddProduct([FromBody]ProductDto product)
     {
          try
          {
               await _productService.AddProduct(product);
               return Accepted();
          }
          catch (Exception ex)
          {
               return BadRequest(ex.Message);
          }
     }
     
     [ValidateUserId]
     [CheckAdminRole]
     [HttpPut]
     public async Task<IActionResult> UpdateProduct([FromBody]ProductDto product)
     {
          try
          {
               await _productService.UpdateProduct(product);
               return Accepted();
          }
          catch (Exception ex)
          {
               return BadRequest(ex.Message);
          }
     }
     
     [ValidateUserId]
     [CheckAdminRole]
     [HttpDelete("{id}")]
     public async Task<IActionResult> DeleteProduct([FromRoute]int id)
     {
          try
          {
               await _productService.DeleteProduct(id);
               return Accepted();
          }
          catch (Exception ex)
          {
               return BadRequest(ex.Message);
          }
     }
}