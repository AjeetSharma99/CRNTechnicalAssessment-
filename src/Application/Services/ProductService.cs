using Application.DTOs; using Application.Interfaces; using Domain.Entities; using Infrastructure.Data; using Microsoft.EntityFrameworkCore;
namespace Application.Services;
public class ProductService(AppDbContext db):IProductService {
 public async Task<IReadOnlyList<ProductDto>> GetAllAsync(int page,int pageSize,CancellationToken ct){
  page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
  return await db.Products.AsNoTracking().Include(x=>x.Items).OrderBy(x=>x.Id).Skip((page-1)*pageSize).Take(pageSize)
   .Select(x=>new ProductDto(x.Id,x.ProductName,x.CreatedBy,x.CreatedOn,x.ModifiedBy,x.ModifiedOn,x.Items.Sum(i=>i.Quantity))).ToListAsync(ct);
 }
 public async Task<ProductDto?> GetByIdAsync(int id,CancellationToken ct)=>await db.Products.AsNoTracking().Include(x=>x.Items).Where(x=>x.Id==id)
  .Select(x=>new ProductDto(x.Id,x.ProductName,x.CreatedBy,x.CreatedOn,x.ModifiedBy,x.ModifiedOn,x.Items.Sum(i=>i.Quantity))).FirstOrDefaultAsync(ct);
 public async Task<ProductDto> CreateAsync(CreateProductDto dto,string user,CancellationToken ct){
  var p=new Product{ProductName=dto.ProductName.Trim(),CreatedBy=user,CreatedOn=DateTime.UtcNow};
  p.Items.Add(new Item{Quantity=dto.Quantity}); db.Products.Add(p); await db.SaveChangesAsync(ct);
  return (await GetByIdAsync(p.Id,ct))!;
 }
 public async Task<bool> UpdateAsync(int id,UpdateProductDto dto,string user,CancellationToken ct){
  var p=await db.Products.Include(x=>x.Items).FirstOrDefaultAsync(x=>x.Id==id,ct); if(p is null)return false;
  p.ProductName=dto.ProductName.Trim(); p.ModifiedBy=user;p.ModifiedOn=DateTime.UtcNow;
  var item=p.Items.FirstOrDefault(); if(item is null)p.Items.Add(new Item{Quantity=dto.Quantity}); else item.Quantity=dto.Quantity;
  await db.SaveChangesAsync(ct); return true;
 }
 public async Task<bool> DeleteAsync(int id,CancellationToken ct){var p=await db.Products.FindAsync([id],ct);if(p is null)return false;db.Products.Remove(p);await db.SaveChangesAsync(ct);return true;}
}