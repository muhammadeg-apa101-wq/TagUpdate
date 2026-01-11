using FruitablesFrontToBack.Areas.Admin.ViewModels.ProductVMs;
using FruitablesFrontToBack.Data;
using FruitablesFrontToBack.Helpers;
using FruitablesFrontToBack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FruitablesFrontToBack.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public ProductController(IWebHostEnvironment env, AppDbContext context)
        {
            _env = env;
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int take = 5)
        {
            var productIds = await _context.Products
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * take)
                .Take(take)
                .Select(p => p.Id)
                .ToListAsync();

            var getAllProductVMs = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new GetAllProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    Description = p.Description,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    Tags = p.ProductTags.Select(pt => pt.Tag.Name)
                })
                .ToListAsync();

            int pageCount = await GetPageCount(take);

            var paginate = new Paginate<GetAllProductVM>(getAllProductVMs, page, pageCount);

            return View(paginate);
        }

        public async Task<int> GetPageCount(int take)
        {
            var count = await _context.Products.Where(p => !p.IsDeleted).CountAsync();
            return (int)Math.Ceiling((decimal)count / take);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories
                            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                            .ToList();

            ViewBag.Tags = _context.Tags
                .AsNoTracking()
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
                .ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM createProductVM)
        {
            ViewBag.Categories = _context.Categories
                 .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                 .ToList();

            ViewBag.Tags = _context.Tags
                .AsNoTracking()
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
                .ToList();

            if (!ModelState.IsValid) return View(createProductVM);

            if (createProductVM.Image == null)
            {
                ModelState.AddModelError("Image", "Şəkil seçilməlidir");
                return View(createProductVM);
            }

            if (!createProductVM.Image.CheckFileType("image") || !createProductVM.Image.CheckFileSize(2048))
            {
                ModelState.AddModelError("Image", "Yalnız şəkil (jpg, png, webp) və maksimal ölçü 2MB olmalıdır");
                return View(createProductVM);
            }

            var fileName = createProductVM.Image.GenerateFileName();
            var filePath = _env.WebRootPath.GetFilePath("img", fileName);
            createProductVM.Image.SaveFile(filePath);

            var product = new Product
            {
                Name = createProductVM.Name,
                Price = createProductVM.Price,
                Description = createProductVM.Description,
                ImageUrl = fileName,
                CategoryId = createProductVM.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // save tags
            if (createProductVM.TagIds != null && createProductVM.TagIds.Any())
            {
                var productTags = createProductVM.TagIds
                    .Distinct()
                    .Select(tagId => new ProductTag { ProductId = product.Id, TagId = tagId })
                    .ToList();

                _context.ProductTags.AddRange(productTags);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {

                var product = await _context.Products
                    .AsNoTracking()
                    .Include(p => p.ProductTags)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null) return NotFound();

                var vm = new UpdateProductVM
                {
                    Id = product.Id,
                    Photo = product.ImageUrl,
                    Name = product.Name,
                    Price = product.Price,
                    CategoryId = product.CategoryId,
                    Description = product.Description,
                    TagIds = product.ProductTags?.Select(pt => pt.TagId).ToList()
                };

                ViewBag.Categories = _context.Categories
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();

                ViewBag.Tags = _context.Tags
                    .AsNoTracking()
                    .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
                    .ToList();

                return View(vm);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, UpdateProductVM vm)
        {
            ViewBag.Categories = _context.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            ViewBag.Tags = _context.Tags
                .AsNoTracking()
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
                .ToList();

            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            var product = await _context.Products
                .Include(p => p.ProductTags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            product.Name = vm.Name;
            product.Price = vm.Price;
            product.CategoryId = vm.CategoryId;
            product.Description = vm.Description;

            if (vm.Image != null)
            {
                if (!vm.Image.CheckFileType("image") || !vm.Image.CheckFileSize(2048))
                {
                    ModelState.AddModelError("Image", "Yalnız şəkil (jpg, png, webp) və maksimal ölçü 2MB olmalıdır");
                    return View(vm);
                }

                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldPath = _env.WebRootPath.GetFilePath("img", product.ImageUrl);
                    oldPath.DeleteFile();
                }

                var newFileName = vm.Image.GenerateFileName();
                var newFilePath = _env.WebRootPath.GetFilePath("img", newFileName);
                vm.Image.SaveFile(newFilePath);
                product.ImageUrl = newFileName;
            }

          
            var existingTags = product.ProductTags?.ToList() ?? new List<ProductTag>();
            if (existingTags.Any())
            {
                _context.ProductTags.RemoveRange(existingTags);
            }

            if (vm.TagIds != null && vm.TagIds.Any())
            {
                var newProductTags = vm.TagIds.Distinct()
                    .Select(tagId => new ProductTag { ProductId = product.Id, TagId = tagId })
                    .ToList();
                _context.ProductTags.AddRange(newProductTags);
            }

            await _context.SaveChangesAsync();

           
            TempData["Success"] = "Product updated successfully.";

            
            return RedirectToAction(nameof(Update), new { id = product.Id });

        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var product = await _context.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            var vm = new DetailProductVM
            {
                Id = product.Id,
                Photo = product.ImageUrl,
                Name = product.Name,
                Price = product.Price,
                CategoryName = product.Category?.Name,
                Description = product.Description

            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Product? product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            var filePath = _env.WebRootPath.GetFilePath("img", product.ImageUrl);
            filePath.DeleteFile();
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
        public class DeleteTagRequest
        {
            public int ProductId { get; set; }
            public int TagId { get; set; }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTag([FromBody] DeleteTagRequest request)
        {
            if (request == null) return Json(new { success = false, message = "Invalid request." });

            var productTag = await _context.ProductTags
                .FirstOrDefaultAsync(pt => pt.ProductId == request.ProductId && pt.TagId == request.TagId);

            if (productTag == null) return Json(new { success = false, message = "Tag association not found." });

            _context.ProductTags.Remove(productTag);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Tag deleted." });
        }
    }
}
