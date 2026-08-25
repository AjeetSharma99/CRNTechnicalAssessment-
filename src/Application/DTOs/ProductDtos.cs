namespace Application.DTOs;
public record ProductDto(int Id,string ProductName,string CreatedBy,DateTime CreatedOn,string? ModifiedBy,DateTime? ModifiedOn,int TotalQuantity);
public record CreateProductDto(string ProductName,int Quantity);
public record UpdateProductDto(string ProductName,int Quantity);