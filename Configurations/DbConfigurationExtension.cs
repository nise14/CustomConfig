using CustomConfiguration.Context;
using Microsoft.EntityFrameworkCore;

namespace CustomConfiguration.Configurations;

public static class DbConfigurationExtension
{
    public static IConfigurationBuilder AddDatabaseConfiguration(this IConfigurationBuilder builder,
        IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        return builder.Add(new DbConfigurationSource(dbFactory));
    }
}