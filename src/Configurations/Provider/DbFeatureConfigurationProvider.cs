using Microsoft.EntityFrameworkCore;
using Sample_FeatureManagement.Data;

namespace Sample_FeatureManagement.Configurations.Provider;

public class DbFeatureConfigurationProvider(DbContextOptions<FeatureDbContext> options) : ConfigurationProvider
{

	// Carica i flag dal DB e costruisce la sezione FeatureManagement:{FeatureName} = "true"/"false"
	public override void Load()
	{
		using var db = new FeatureDbContext(options);
		var flags = db.FeatureFlags.AsNoTracking().ToList();

		var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		foreach (var f in flags)
		{
			// La chiave qui è FeatureManagement:{FeatureName}
			data[$"FeatureManagement:{f.Name}"] = f.IsEnabled ? "true" : "false";
		}

		Data = data;
	}

	// Metodo helper per aggiornare i dati e notificare i ChangeToken
	public void Refresh()
	{
		Load();
		OnReload();
	}
}