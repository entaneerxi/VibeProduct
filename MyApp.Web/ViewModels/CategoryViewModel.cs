using System.ComponentModel.DataAnnotations;

namespace MyApp.Web.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public int ProductCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
