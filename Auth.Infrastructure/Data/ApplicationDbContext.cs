using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            
            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);
                
            entity.Property(u => u.PasswordHash)
                .IsRequired();
                
            entity.Property(u => u.Salt)
                .IsRequired();
                
            entity.Property(u => u.CreatedAt)
                .IsRequired();
                
            entity.HasIndex(u => u.Email)
                .IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }
}