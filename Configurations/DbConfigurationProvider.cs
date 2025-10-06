using CustomConfiguration.Context;
using Microsoft.EntityFrameworkCore;

namespace CustomConfiguration.Configurations;

public class DbConfigurationProvider : ConfigurationProvider, IDisposable
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly Timer _timer;

    public DbConfigurationProvider(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
        var interval = TimeSpan.FromSeconds(5);
        _timer = new Timer(ConfigureRefreshProvider, null, interval, interval);
    }

    private void ConfigureRefreshProvider(object? state)
    {
        Load();
        OnReload();
    }

    public override void Load()
    {
        Dictionary<string, string> data = [];
        var context = _dbFactory.CreateDbContext();
        var configurations = context.Configurations.ToList();

        foreach (var configuration in configurations)
        {
            data[configuration.Key] = configuration.Value;
        }

        Data = data!;

        base.Load();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer?.Dispose();
        }
    }
}