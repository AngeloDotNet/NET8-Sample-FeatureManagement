using Microsoft.EntityFrameworkCore;
using Sample_FeatureManagement.Configurations.Provider;
using Sample_FeatureManagement.Data;

namespace Sample_FeatureManagement.Configurations.Source;

public class DbFeatureConfigurationSource(DbContextOptions<FeatureDbContext> options) : IConfigurationSource
{
	public DbContextOptions<FeatureDbContext> Options { get; } = options;

	// Provider viene impostato dal Build() e può essere usato esternamente per fare Refresh()
	public DbFeatureConfigurationProvider? Provider { get; private set; }

	public IConfigurationProvider Build(IConfigurationBuilder builder)
	{
		Provider = new DbFeatureConfigurationProvider(Options);
		// Caricare subito per avere valori iniziali già disponibili
		Provider.Load();
		return Provider;
	}
}