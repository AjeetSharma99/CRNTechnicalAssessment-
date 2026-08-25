using Application.DTOs;
namespace Application.Interfaces;
public interface IProductService {
 Task<IReadOnlyList<ProductDto>> GetAllAsync(int page,int pageSize,CancellationToken ct);
 Task<ProductDto?> GetByIdAsync(int id,CancellationToken ct);
 Task<ProductDto> CreateAsync(CreateProductDto dto,string user,CancellationToken ct);
 Task<bool> UpdateAsync(int id,UpdateProductDto dto,string user,CancellationToken ct);
 Task<bool> DeleteAsync(int id,CancellationToken ct);
}