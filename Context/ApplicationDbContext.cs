using CustomConfiguration.Entity;
using Microsoft.EntityFrameworkCore;

namespace CustomConfiguration.Context;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Configuration> Configurations { get; set; }
}