using FruitablesFrontToBack.Areas.Admin.ViewModels.CategoryVMs;
using FruitablesFrontToBack.Areas.Admin.ViewModels.TagVMs;
using FruitablesFrontToBack.Data;
using FruitablesFrontToBack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FruitablesFrontToBack.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagController : Controller
    {

        public readonly AppDbContext _context;

        public TagController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Tag> tags = await _context.Tags
                    .OrderByDescending(m => m.Id)
                    .Where(m => !m.IsDeleted)
                    .ToListAsync();

            IEnumerable<GetAllTagVM> getAllTagVMs = tags.Select(m => new GetAllTagVM
            {
                Id = m.Id,
                Name = m.Name,
            });

            return View(getAllTagVMs);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTagVM createTagVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            bool isExist = await _context.Tags
                .AnyAsync(m => m.Name.ToLower().Trim() == createTagVM.Name.ToLower().Trim());
            if (isExist)
            {
                ModelState.AddModelError("Name", "This tag name already exist");
                return View();
            }
            Tag newTag = new()
            {
                Name = createTagVM.Name,
            };
            await _context.Tags.AddAsync(newTag);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int id)
        {
            Tag? tags = await _context.Tags
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (tags == null) return NotFound();
            GetTagByIdVM getTagByIdVM = new()
            {
                Name = tags.Name
            };
            return View(getTagByIdVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Tag? tag = await _context.Tags
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (tag == null) return NotFound();
            tag.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            Tag? tag = await _context.Tags
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (tag == null) return NotFound();
            UpdateTagVM updateTagVM = new()
            {
                Name = tag.Name,
            };
            return View(updateTagVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, UpdateTagVM updateTagVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Tag? tag = await _context.Tags
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (tag == null) return NotFound();
            bool isExist = await _context.Tags
                .AnyAsync(m => m.Name.ToLower().Trim() == updateTagVM.Name.ToLower().Trim()
                && m.Id != id);
            if (isExist)
            {
                ModelState.AddModelError("Name", "This tag name already exist");
                return View();
            }
            tag.Name = updateTagVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
