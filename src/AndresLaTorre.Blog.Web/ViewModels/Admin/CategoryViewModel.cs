using System.ComponentModel.DataAnnotations;

namespace AndresLaTorre.Blog.Web.ViewModels.Admin;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    public string? Description { get; set; }

    public int PostCount { get; set; }
}
