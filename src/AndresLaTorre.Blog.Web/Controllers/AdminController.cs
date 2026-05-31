using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Services.Interfaces;
using AndresLaTorre.Blog.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AndresLaTorre.Blog.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IPostService _postService;
    private readonly ICategoryService _categoryService;
    private readonly IImageStorageService _imageStorageService;

    public AdminController(
        IPostService postService,
        ICategoryService categoryService,
        IImageStorageService imageStorageService)
    {
        _postService = postService;
        _categoryService = categoryService;
        _imageStorageService = imageStorageService;
    }

    public async Task<IActionResult> Index()
    {
        var (posts, _) = await _postService.GetPagedPostsAsync(1, 100, onlyPublished: false);
        return View(posts);
    }

    [HttpGet]
    public async Task<IActionResult> CreatePost()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(new PostCreateViewModel { AvailableCategories = categories });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePost(PostCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCategories = await _categoryService.GetAllCategoriesAsync();
            return View(model);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;

        var post = new Post
        {
            Title = model.Title,
            Content = model.Content,
            Excerpt = model.Excerpt,
            CoverImageUrl = model.CoverImageUrl,
            IsPublished = model.IsPublished,
            AuthorId = userId,
            PublishedAt = model.IsPublished ? DateTime.UtcNow : null
        };

        await _postService.CreatePostAsync(post, model.SelectedCategoryIds);
        TempData["Success"] = "Artículo creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditPost(int id)
    {
        var post = await _postService.GetPostByIdAsync(id);
        if (post == null) return NotFound();

        var categories = await _categoryService.GetAllCategoriesAsync();
        var model = new PostEditViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Excerpt = post.Excerpt,
            CoverImageUrl = post.CoverImageUrl,
            IsPublished = post.IsPublished,
            SelectedCategoryIds = post.PostCategories.Select(pc => pc.CategoryId).ToList(),
            AvailableCategories = categories
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(PostEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCategories = await _categoryService.GetAllCategoriesAsync();
            return View(model);
        }

        var post = new Post
        {
            Id = model.Id,
            Title = model.Title,
            Content = model.Content,
            Excerpt = model.Excerpt,
            CoverImageUrl = model.CoverImageUrl,
            IsPublished = model.IsPublished
        };

        await _postService.UpdatePostAsync(post, model.SelectedCategoryIds);
        TempData["Success"] = "Artículo actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePost(int id)
    {
        await _postService.DeletePostAsync(id);
        TempData["Success"] = "Artículo eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var viewModels = categories.Select(c => new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            PostCount = c.PostCategories.Count
        });
        return View(viewModels);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryViewModel model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Categories));

        var category = new Category
        {
            Name = model.Name,
            Description = model.Description
        };

        await _categoryService.CreateCategoryAsync(category);
        TempData["Success"] = "Categoría creada exitosamente.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryViewModel model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Categories));

        var category = await _categoryService.GetCategoryByIdAsync(model.Id);
        if (category == null) return NotFound();

        category.Name = model.Name;
        category.Description = model.Description;

        await _categoryService.UpdateCategoryAsync(category);
        TempData["Success"] = "Categoría actualizada exitosamente.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _categoryService.DeleteCategoryAsync(id);
        TempData["Success"] = "Categoría eliminada exitosamente.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file provided.");

        using var stream = file.OpenReadStream();
        var imageUrl = await _imageStorageService.SaveImageAsync(stream, file.FileName, file.ContentType);
        return Ok(new { url = imageUrl });
    }
}
