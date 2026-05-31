using System.ComponentModel.DataAnnotations;
using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.ViewModels.Admin;

public class PostEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "El contenido es obligatorio")]
    public string Content { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
    public string? Excerpt { get; set; }

    public string? CoverImageUrl { get; set; }

    public bool IsPublished { get; set; }

    public List<int> SelectedCategoryIds { get; set; } = new();
    public IEnumerable<Category> AvailableCategories { get; set; } = Enumerable.Empty<Category>();
}
