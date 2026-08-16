using BusinessPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessPlatform.Api.Data;

public class AppDbContext : DbContext
{
      public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }
    
        public DbSet<Customer> Customers { get; set; }   
}