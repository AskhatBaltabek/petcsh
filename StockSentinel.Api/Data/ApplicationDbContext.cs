using Microsoft.EntityFrameworkCore;
using StockSentinel.Api.Models;

namespace StockSentinel.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Stock> Stocks => Set<Stock>();
}