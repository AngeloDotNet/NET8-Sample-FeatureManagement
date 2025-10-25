using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Sample_FeatureManagement.Configurations;
using Sample_FeatureManagement.Data;

namespace Sample_FeatureManagement.Controllers;

[ApiController]
[Route("[controller]")]
public class FeaturesController(FeatureDbContext db, FeatureConfigurationRefresher refresher, IFeatureManagerSnapshot featureManagerSnapshot) : ControllerBase
{
	[HttpGet]
	public async Task<IEnumerable<object>> GetAll()
	{
		return await db.FeatureFlags
						.AsNoTracking()
						.Select(f => new { f.Name, f.IsEnabled })
						.ToListAsync();
	}

	[HttpGet("{name}/is-enabled")]
	public async Task<IActionResult> IsEnabled(string name)
	{
		// Usa IFeatureManagerSnapshot per leggere lo stato attuale dal provider IConfiguration
		bool enabled = await featureManagerSnapshot.IsEnabledAsync(name);
		return Ok(new { Name = name, Enabled = enabled });
	}

	[HttpPost("{name}/toggle")]
	public async Task<IActionResult> Toggle(string name)
	{
		var flag = await db.FeatureFlags.FirstOrDefaultAsync(f => f.Name == name);
		if (flag == null) return NotFound();

		flag.IsEnabled = !flag.IsEnabled;
		await db.SaveChangesAsync();

		// Ricarica il provider in memoria così Microsoft.FeatureManagement leggerà il nuovo valore
		refresher.Refresh();

		return Ok(new { Name = name, Enabled = flag.IsEnabled });
	}
}