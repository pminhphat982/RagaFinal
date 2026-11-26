using Afrodite.Models;
using Afrodite.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;
namespace Afrodite.Controllers
{
    public class ManageProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ManageProductController(
            ApplicationDbContext context, 
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        
        [HttpGet]
        [Authorize(Roles = "AdminTổng")]
        public IActionResult ManageProduct()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Select(p => new ManageProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl,
                    ShortDescription = p.ShortDescription,
                    Price = p.Price
                })
                .ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            var model = new CreateProductDto
            {
                Categories = _context.Categories
                    .Select(c => new CategoryDto
                    {
                        CategoryId = c.CategoryId,
                        Name = c.Name
                    })
                    .ToList(),
                Brand = _context.Brand
                    .Select(b => new BrandDto
                    {
                        BrandId = b.BrandId,
                        Name = b.Name
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto productDto, IFormFile ImageUrl)
        {
            // Kiểm tra dữ liệu đầu vào
            if (productDto == null)
            {
                return BadRequest("Dữ liệu sản phẩm không hợp lệ");
            }

            try 
            {
                // Tạo đối tượng sản phẩm mới
                var product = new Products
                {
                    Name = productDto.Name,
                    Price = productDto.Price,
                    ShortDescription = productDto.ShortDescription,
                    Description = productDto.Description,
                    Stock = productDto.Stock,
                    CategoryId = productDto.CategoryId,
                    BrandId = productDto.BrandId
                };

                // Xử lý upload ảnh
                if (ImageUrl != null && ImageUrl.Length > 0)
                {
                    // Tạo tên file duy nhất
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageUrl.FileName;
                    
                    // Tạo đường dẫn lưu file
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
                    
                    // Đảm bảo thư mục tồn tại
                    Directory.CreateDirectory(uploadsFolder);

                    // Đường dẫn đầy đủ của file
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Lưu file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageUrl.CopyToAsync(fileStream);
                    }

                    // Lưu đường dẫn ảnh vào sản phẩm
                    product.ImageUrl = $"/uploads/products/{uniqueFileName}";
                }

                // Thêm sản phẩm vào context
                _context.Products.Add(product);

                // Lưu thay đổi vào database
                await _context.SaveChangesAsync();

                // Thông báo thành công
                TempData["SuccessMessage"] = "Sản phẩm đã được tạo thành công!";

                // Chuyển hướng hoặc render view
                return RedirectToAction(nameof(ManageProduct));
            }
            catch (Exception ex)
            {
                // Thêm lỗi vào ModelState
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo sản phẩm: " + ex.Message);

                // Reload lại danh sách categories và brands
                productDto.Categories = _context.Categories
                    .Select(c => new CategoryDto
                    {
                        CategoryId = c.CategoryId,
                        Name = c.Name
                    })
                    .ToList();

                productDto.Brand = _context.Brand
                    .Select(b => new BrandDto
                    {
                        BrandId = b.BrandId,
                        Name = b.Name
                    })
                    .ToList();

                return View(productDto);
            }
        }

        [HttpGet]
        public IActionResult ProductDetail(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Select(p => new ManageProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl,
                    ShortDescription = p.ShortDescription,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Categories = new CategoryDto 
                    { 
                        CategoryId = p.Category.CategoryId, 
                        Name = p.Category.Name 
                    },
                    Brand = new BrandDto 
                    { 
                        BrandId = p.Brand.BrandId, 
                        Name = p.Brand.Name 
                    }
                })
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            var model = new CreateProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                Categories = _context.Categories
                    .Select(c => new CategoryDto
                    {
                        CategoryId = c.CategoryId,
                        Name = c.Name
                    })
                    .ToList(),
                Brand = _context.Brand
                    .Select(b => new BrandDto
                    {
                        BrandId = b.BrandId,
                        Name = b.Name
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(CreateProductDto productDto, IFormFile ImageUrl)
        {
            if (productDto == null)
            {
                return BadRequest("Dữ liệu sản phẩm không hợp lệ");
            }

            try 
            {
                var existingProduct = await _context.Products.FindAsync(productDto.ProductId);
                
                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Cập nhật thông tin sản phẩm
                existingProduct.Name = productDto.Name;
                existingProduct.Price = productDto .Price;
                existingProduct.ShortDescription = productDto.ShortDescription;
                existingProduct.Description = productDto.Description;
                existingProduct.Stock = productDto.Stock;
                existingProduct.CategoryId = productDto.CategoryId;
                existingProduct.BrandId = productDto.BrandId;

                // Xử lý upload ảnh
                if (ImageUrl != null && ImageUrl.Length > 0)
                {
                    // Tạo tên file duy nhất
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageUrl.FileName;
                    
                    // Tạo đường dẫn lưu file
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
                    
                    // Đảm bảo thư mục tồn tại
                    Directory.CreateDirectory(uploadsFolder);

                    // Đường dẫn đầy đủ của file
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Lưu file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageUrl.CopyToAsync(fileStream);
                    }

                    // Cập nhật đường dẫn ảnh vào sản phẩm
                    existingProduct.ImageUrl = $"/uploads/products/{uniqueFileName}";
                }

                // Lưu thay đổi vào database
                await _context.SaveChangesAsync();

                // Thông báo thành công
                TempData["SuccessMessage"] = "Sản phẩm đã được cập nhật thành công!";

                // Chuyển hướng hoặc render view
                return RedirectToAction(nameof(ManageProduct));
            }
            catch (Exception ex)
            {
                // Thêm lỗi vào ModelState
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật sản phẩm: " + ex.Message);

                // Reload lại danh sách categories và brands
                productDto.Categories = _context.Categories
                    .Select(c => new CategoryDto
                    {
                        CategoryId = c.CategoryId,
                        Name = c.Name
                    })
                    .ToList();

                productDto.Brand = _context.Brand
                    .Select(b => new BrandDto
                    {
                        BrandId = b.BrandId,
                        Name = b.Name
                    })
                    .ToList();

                return View(productDto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sản phẩm đã được xóa thành công!";
            return RedirectToAction(nameof(ManageProduct));
        }
    }
}