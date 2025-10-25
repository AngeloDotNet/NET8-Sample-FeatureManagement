using System.ComponentModel.DataAnnotations;

namespace Sample_FeatureManagement.Entities;

public class FeatureFlag
{
	[Key]
	public int Id { get; set; }

	[Required]
	public string Name { get; set; } = null!;
	public bool IsEnabled { get; set; }
}