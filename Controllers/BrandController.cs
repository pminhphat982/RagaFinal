namespace Afrodite.Controllers
{
    public class BrandController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BrandController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Danh sách danh mục
        public IActionResult ListBrand()
        {
            var brand = _context.Brand
                .Select(b => new BrandDto
                {
                    BrandId = b.BrandId,
                    Name = b.Name,
                })
                .ToList();

            return View(brand);
        }

        // Tạo danh mục mới
        public IActionResult Create()
        {
            // Truyền một model mới
            var model = new BrandDto();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BrandDto BrandDto)
        {
            if (ModelState.IsValid)
            {
                var Brand = new Brand
                {
                    Name = BrandDto.Name,
                };

                _context.Brand.Add(Brand);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ListBrand));
            }

            return View(BrandDto);
        }

        // Chỉnh sửa danh mục
        public IActionResult Edit(int id)
        {
            var Brand = _context.Brand
                .Where(b => b.BrandId == id)
                .Select(b => new BrandDto
                {
                    BrandId = b.BrandId,
                    Name = b.Name,
                })
                .FirstOrDefault();

            if (Brand == null)
            {
                return NotFound();
            }

            return View(Brand); // Gọi dữ liệu từ database và hiển thị trong view
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BrandDto BrandDto)
        {
            if (ModelState.IsValid)
            {
                var Brand = await _context.Brand.FindAsync(BrandDto.BrandId);

                if (Brand == null)
                {
                    return NotFound();
                }

                Brand.Name = BrandDto.Name; // Cập nhật dữ liệu từ form vào database

                await _context.SaveChangesAsync(); // Lưu thay đổi vào database
                return RedirectToAction(nameof(ListBrand));
            }

            return View(BrandDto); // Trả lại view nếu có lỗi
        }

        // Xóa danh mục
        public async Task<IActionResult> Delete(int id)
        {
            var Brand = await _context.Brand.FindAsync(id);

            if (Brand == null)
            {
                return NotFound();
            }

            _context.Brand.Remove(Brand);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ListBrand));
        }
    }
}