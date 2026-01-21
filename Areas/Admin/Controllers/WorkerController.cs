using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewEvent.Areas.Admin.ViewModels;
using NewEvent.DAL;
using NewEvent.Models;
using NewEvent.Utilities.Enums;
using NewEvent.Utilities.Extensions;

namespace NewEvent.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.ToListAsync();
            return View(workers);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateWorkerVm createWorkerVm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (!createWorkerVm.ImageFile.ValidateType("image")) 
            {
                ModelState.AddModelError("Image", "Select correct image format!");
              return View(createWorkerVm);
            }
            if (createWorkerVm.ImageFile.ValidateSize(FileSize.GB, 2)) 
            {
                ModelState.AddModelError("Image", "Size msut be less than 100 kb");
                return View(createWorkerVm);
            }

            Worker worker = new()
            {
                Image= await createWorkerVm.ImageFile.CreateFileAsync(_env.WebRootPath, "assets", "images"),
                Name = createWorkerVm.Name,
                Designation= createWorkerVm.Designation,
            };

            
            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

            UpdateWorkerVm updateWorkerVm = new()
            {
                Id = worker.Id,
                Name = worker.Name,
                Designation = worker.Designation,
            };
            return View(updateWorkerVm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int? id, UpdateWorkerVm updateWorkerVm)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

            if(await _context.Workers.AnyAsync(w => w.Name == updateWorkerVm.Name && w.Id != id))
            {
                ModelState.AddModelError("Name", "This worker fullname is already taken by another worker");
                return View(updateWorkerVm);
            }

            worker.Name = updateWorkerVm.Name;

            if(updateWorkerVm.ImageFile != null)
            {
                if (!updateWorkerVm.ImageFile.ValidateType("image"))
                {
                    ModelState.AddModelError("Image", "Select correct image format!");
                    return View(updateWorkerVm);
                }
                if (updateWorkerVm.ImageFile.ValidateSize(FileSize.GB, 2))
                {
                    ModelState.AddModelError("Image", "Size msut be less than 100 kb");
                    return View(updateWorkerVm);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
