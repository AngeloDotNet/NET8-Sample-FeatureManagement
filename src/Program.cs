using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Sample_FeatureManagement.Configurations;
using Sample_FeatureManagement.Configurations.Source;
using Sample_FeatureManagement.Data;
using Sample_FeatureManagement.Entities;

namespace Sample_FeatureManagement;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		// Configura DbContextOptions per SQLite (file locale features.db)
		var dbFile = "Data/features.db";
		var optionsBuilder = new DbContextOptionsBuilder<FeatureDbContext>();
		optionsBuilder.UseSqlite($"Data Source={dbFile}");
		var dbOptions = optionsBuilder.Options;

		// Crea il custom source e lo aggiungiamo alla configuration del builder
		var dbFeatureSource = new DbFeatureConfigurationSource(dbOptions);

		//builder.Services.AddAuthorization();
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		// Aggiungo la fonte DB alla ConfigurationManager (ConfigurationManager implementa IConfigurationBuilder)
		((IConfigurationBuilder)builder.Configuration).Add(dbFeatureSource);

		// Registrazioni DI
		builder.Services.AddControllers();

		// Registriamo il DbContext per poter fare operazioni CRUD (usando le stesse options)
		builder.Services.AddDbContext<FeatureDbContext>(opt => opt.UseSqlite($"Data Source={dbFile}"));

		// Registriamo FeatureManagement (leggerà i valori dalla sezione FeatureManagement della IConfiguration)
		builder.Services.AddFeatureManagement();

		// Servizio che permette di forzare il refresh del provider a runtime
		builder.Services.AddSingleton(new FeatureConfigurationRefresher(dbFeatureSource));

		var app = builder.Build();

		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		// Ensure DB created + seed iniziale (solo demo)
		using (var scope = app.Services.CreateScope())
		{
			var scopedServices = scope.ServiceProvider;
			var db = new FeatureDbContext(dbOptions);
			db.Database.EnsureCreated();

			if (!db.FeatureFlags.Any())
			{
				db.FeatureFlags.AddRange(
					new FeatureFlag { Name = "BetaFeature", IsEnabled = false },
					new FeatureFlag { Name = "LegacyFeature", IsEnabled = true }
				);
				db.SaveChanges();
			}
		}

		// Map controllers
		app.MapControllers();

		app.UseHttpsRedirection();
		app.Run();
	}
}