using Microsoft.EntityFrameworkCore;
using Sample_FeatureManagement.Entities;

namespace Sample_FeatureManagement.Data;

public class FeatureDbContext(DbContextOptions<FeatureDbContext> options) : DbContext(options)
{
	public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
}