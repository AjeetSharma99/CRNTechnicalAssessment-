using Domain.Entities; using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options){
 public DbSet<Product> Products=>Set<Product>(); public DbSet<Item> Items=>Set<Item>(); public DbSet<AppUser> AppUsers=>Set<AppUser>(); public DbSet<RefreshToken> RefreshTokens=>Set<RefreshToken>();
 protected override void OnModelCreating(ModelBuilder b){
  b.Entity<Product>().ToTable("Product"); b.Entity<Product>().HasKey(x=>x.Id); b.Entity<Product>().Property(x=>x.ProductName).HasMaxLength(255).IsRequired(); b.Entity<Product>().Property(x=>x.CreatedBy).HasMaxLength(100).IsRequired();
  b.Entity<Item>().ToTable("Item"); b.Entity<Item>().HasKey(x=>x.Id); b.Entity<Item>().HasOne(x=>x.Product).WithMany(x=>x.Items).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<AppUser>().ToTable("AppUser"); b.Entity<RefreshToken>().ToTable("RefreshToken");
 }
}
public class AppUser {public int Id{get;set;} public string UserName{get;set;}="";public string PasswordHash{get;set;}="";public string Role{get;set;}="User";}
public class RefreshToken {public int Id{get;set;} public int AppUserId{get;set;} public string Token{get;set;}="";public DateTime ExpiresOn{get;set;}public bool Revoked{get;set;}public AppUser AppUser{get;set;}=null!;}