using Sample_FeatureManagement.Configurations.Source;

namespace Sample_FeatureManagement.Configurations;

public class FeatureConfigurationRefresher(DbFeatureConfigurationSource source)
{
	public void Refresh()
	{
		source.Provider?.Refresh();
	}
}