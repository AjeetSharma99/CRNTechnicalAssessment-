using Application.DTOs;using Application.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController][Authorize][Route("api/v1/products")]
public class ProductsController(IProductService service):ControllerBase{
 [HttpGet] public async Task<IActionResult> GetAll([FromQuery]int page=1,[FromQuery]int pageSize=20,CancellationToken ct=default)=>Ok(await service.GetAllAsync(page,pageSize,ct));
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id,CancellationToken ct){var x=await service.GetByIdAsync(id,ct);return x is null?NotFound(new{message="Product not found"}):Ok(x);}
 [HttpPost] public async Task<IActionResult> Create(CreateProductDto dto,CancellationToken ct){if(string.IsNullOrWhiteSpace(dto.ProductName)||dto.Quantity<0)return BadRequest(new{message="Invalid product data"});var x=await service.CreateAsync(dto,User.Identity?.Name??"system",ct);return CreatedAtAction(nameof(Get),new{id=x.Id},x);}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpdateProductDto dto,CancellationToken ct){if(string.IsNullOrWhiteSpace(dto.ProductName)||dto.Quantity<0)return BadRequest(new{message="Invalid product data"});return await service.UpdateAsync(id,dto,User.Identity?.Name??"system",ct)?NoContent():NotFound(new{message="Product not found"});}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id,CancellationToken ct)=>await service.DeleteAsync(id,ct)?NoContent():NotFound(new{message="Product not found"});
}