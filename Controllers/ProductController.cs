using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Afrodite.Data;
using Afrodite.Models; // Add this to reference the Products model

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ...existing code...

    public IActionResult Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return View("SearchResults", Enumerable.Empty<Products>()); // Use Products instead of Product
        }

        var results = _context.Products
            .Where(p => p.Name.Contains(query) || p.Description.Contains(query))
            .ToList();

        return View("SearchResults", results);
    }
}