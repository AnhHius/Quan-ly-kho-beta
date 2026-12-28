using Microsoft.EntityFrameworkCore;
using QuanLyKho.Api.Models;

namespace QuanLyKho.Api.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
    {
    }

    public DbSet<Organization> Organizations { get; set; }
}