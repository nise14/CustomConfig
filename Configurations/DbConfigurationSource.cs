using CustomConfiguration.Context;
using Microsoft.EntityFrameworkCore;

namespace CustomConfiguration.Configurations;

public class DbConfigurationSource(IDbContextFactory<ApplicationDbContext> dbFactory) : IConfigurationSource
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory = dbFactory;

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new DbConfigurationProvider(_dbFactory);
    }
}