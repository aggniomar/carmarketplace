using CarMarketplace.Data;
using CarMarketplace.Models;
using CarMarketplace.Models.Enums;
using CarMarketplace.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Controllers;

[Authorize]
public class CarsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IContractGeneratorService _contractGenerator;

    public CarsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment, IContractGeneratorService contractGenerator)
    {
        _context = context;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
        _contractGenerator = contractGenerator;
    }

    // GET: Cars
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? make, string? q, int? minPrice, int? maxPrice, int? minYear, int? maxYear)
    {
        var cars = _context.Cars.Include(c => c.Images).AsQueryable();

        if (!string.IsNullOrEmpty(make))
        {
            cars = cars.Where(c => c.Make.Contains(make));
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var keyword = q.Trim();
            cars = cars.Where(c =>
                c.Make.Contains(keyword) ||
                c.Model.Contains(keyword) ||
                (c.Description != null && c.Description.Contains(keyword)) ||
                (c.Location != null && c.Location.Contains(keyword)));
        }
        if (minPrice.HasValue)
        {
            cars = cars.Where(c => c.Price >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            cars = cars.Where(c => c.Price <= maxPrice.Value);
        }
        if (minYear.HasValue)
        {
            cars = cars.Where(c => c.Year >= minYear.Value);
        }
        if (maxYear.HasValue)
        {
            cars = cars.Where(c => c.Year <= maxYear.Value);
        }

        // Show only active cars to non-admins (or maybe everyone for now, requirements say guests view all listing)
        // Requirements: "GUESTS... View ALL car listings". It doesn't explicitly say hide sold/suspended.
        // But usually sold/suspended shouldn't be main view. 
        // Let's filter Suspended cars unless Admin.
        
        if (!User.IsInRole("Admin"))
        {
            cars = cars.Where(c => c.Status != CarStatus.Suspended);
        }

        ViewBag.Make = make;
        ViewBag.Q = q;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.MinYear = minYear;
        ViewBag.MaxYear = maxYear;

        return View(await cars.OrderByDescending(c => c.IsFeatured).ThenByDescending(c => c.CreatedDate).ToListAsync());
    }

    // GET: Cars/MyListings
    [Authorize]
    public async Task<IActionResult> MyListings()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var myCars = await _context.Cars
            .Include(c => c.Images)
            .Include(c => c.Buyer)
            .Where(c => c.SellerId == user.Id)
            .OrderByDescending(c => c.CreatedDate)
            .ToListAsync();

        return View(myCars);
    }

    // GET: Cars/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var car = await _context.Cars
            .Include(c => c.Seller)
            .Include(c => c.Images)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (car == null)
        {
            return NotFound();
        }

        return View(car);
    }

    // GET: Cars/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Cars/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Make,Model,Year,Price,Mileage,Description,Location")] Car car, List<IFormFile> images)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        car.SellerId = user.Id;
        car.CreatedDate = DateTime.UtcNow;
        car.LastUpdated = DateTime.UtcNow;
        car.Status = CarStatus.Active;

        // Remove system-set properties from validation
        ModelState.Remove(nameof(car.SellerId));
        ModelState.Remove(nameof(car.Seller));

        if (ModelState.IsValid)
        {
            // Handle Images
            if (images != null && images.Count > 0)
            {
                foreach (var image in images.Take(5)) // Max 5 images
                {
                    if (image.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cars", fileName);
                        
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        car.Images.Add(new CarImage
                        {
                            ImageUrl = "/images/cars/" + fileName,
                            IsMainImage = car.Images.Count == 0 // First one is main
                        });
                    }
                }
            }

            _context.Add(car);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(car);
    }

    // GET: Cars/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var car = await _context.Cars.Include(c => c.Images).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();

        // Authorization Check
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (car.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        return View(car);
    }

    // POST: Cars/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Make,Model,Year,Price,Mileage,Description,Location,Status")] Car car, List<IFormFile> newImages, List<int> deleteImages)
    {
        if (id != car.Id) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Fetch original car WITH images to manage them
        var carToUpdate = await _context.Cars
            .Include(c => c.Images)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (carToUpdate == null) return NotFound();

        if (carToUpdate.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        // Remove system-set properties from validation to avoid false negatives
        ModelState.Remove(nameof(car.SellerId));
        ModelState.Remove(nameof(car.Seller));

        // Max 5 images in total: existing - deleted + new (same limit as Create)
        const int maxImages = 5;
        var remainingCount = carToUpdate.Images.Count(i => deleteImages == null || !deleteImages.Contains(i.Id));
        var newCount = newImages?.Count(f => f.Length > 0) ?? 0;
        if (remainingCount + newCount > maxImages)
        {
            ModelState.AddModelError(string.Empty,
                $"A car can have at most {maxImages} images. It would have {remainingCount + newCount}; delete some or upload fewer.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Update scalar properties
                carToUpdate.Make = car.Make;
                carToUpdate.Model = car.Model;
                carToUpdate.Year = car.Year;
                carToUpdate.Price = car.Price;
                carToUpdate.Mileage = car.Mileage;
                carToUpdate.Description = car.Description;
                carToUpdate.Location = car.Location;
                carToUpdate.LastUpdated = DateTime.UtcNow;

                // Status Logic
                bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
                if (isAdmin)
                {
                    carToUpdate.Status = car.Status;
                }
                else
                {
                    if (carToUpdate.Status != CarStatus.Suspended)
                    {
                        if (car.Status == CarStatus.Active || car.Status == CarStatus.Sold)
                        {
                            carToUpdate.Status = car.Status;
                        }
                    }
                }

                // Handle Image Deletion
                if (deleteImages != null && deleteImages.Any())
                {
                    var imagesToDelete = carToUpdate.Images.Where(i => deleteImages.Contains(i.Id)).ToList();
                    foreach (var img in imagesToDelete)
                    {
                        // Optional: Delete physical file
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, img.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        _context.CarImages.Remove(img);
                    }
                }

                // Handle New Images
                if (newImages != null && newImages.Count > 0)
                {
                    foreach (var image in newImages)
                    {
                        if (image.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cars", fileName);
                            
                            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await image.CopyToAsync(stream);
                            }

                            carToUpdate.Images.Add(new CarImage
                            {
                                ImageUrl = "/images/cars/" + fileName,
                                IsMainImage = false
                            });
                        }
                    }
                }

                // Make sure exactly one remaining image is the main one
                var remaining = carToUpdate.Images.Where(i => deleteImages == null || !deleteImages.Contains(i.Id)).ToList();
                if (remaining.Count > 0 && !remaining.Any(i => i.IsMainImage))
                {
                    remaining[0].IsMainImage = true;
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarExists(car.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Keep showing the current images when the form is redisplayed
        car.Images = carToUpdate.Images;
        return View(car);
    }

    // GET: Cars/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var car = await _context.Cars
            .Include(c => c.Seller)
            .FirstOrDefaultAsync(m => m.Id == id);
        
        if (car == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (car.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        return View(car);
    }

    // POST: Cars/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
             var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (car.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Forbid();
            }

            // Delete images from disk
            var images = _context.CarImages.Where(i => i.CarId == id).ToList();
            foreach (var img in images)
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, img.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Cars/BoughtCars
    [Authorize]
    public async Task<IActionResult> BoughtCars()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var boughtCars = await _context.Cars
            .Include(c => c.Images)
            .Include(c => c.Seller)
            .Where(c => c.BuyerId == user.Id)
            .OrderByDescending(c => c.SoldDate)
            .ToListAsync();

        return View(boughtCars);
    }

    // POST: Cars/BuyCar/5
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyCar(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var car = await _context.Cars.FindAsync(id);
        if (car == null) return NotFound();

        // Prevent buying your own car
        if (car.SellerId == user.Id)
        {
            TempData["Error"] = "You cannot buy your own car.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Prevent buying already sold cars
        if (car.Status == CarStatus.Sold)
        {
            TempData["Error"] = "This car has already been sold.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Prevent buying suspended cars
        if (car.Status == CarStatus.Suspended)
        {
            TempData["Error"] = "This car is currently suspended and cannot be purchased.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Process purchase
        car.BuyerId = user.Id;
        car.Status = CarStatus.Sold;
        car.SoldDate = DateTime.UtcNow;
        car.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Congratulations! You have successfully purchased the {car.Year} {car.Make} {car.Model}.";
        return RedirectToAction(nameof(BoughtCars));
    }

    // GET: Cars/Contract/5
    [Authorize]
    public async Task<IActionResult> Contract(int id)
    {
        var car = await _context.Cars
            .Include(c => c.Seller)
            .Include(c => c.Buyer)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Only buyer, seller, or admin can view contract
        if (car.BuyerId != user.Id && car.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        // Contract only available for sold cars
        if (car.Status != CarStatus.Sold || car.BuyerId == null)
        {
            TempData["Error"] = "Contract is only available for sold cars.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(car);
    }

    // GET: Cars/DownloadContract/5
    [Authorize]
    public async Task<IActionResult> DownloadContract(int id)
    {
        var car = await _context.Cars
            .Include(c => c.Seller)
            .Include(c => c.Buyer)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (car == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // Only buyer, seller, or admin can download contract
        if (car.BuyerId != user.Id && car.SellerId != user.Id && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        // Contract only available for sold cars
        if (car.Status != CarStatus.Sold || car.BuyerId == null || car.Buyer == null)
        {
            return NotFound();
        }

        // Generate contract text
        var contractText = _contractGenerator.GenerateContractText(car);

        // Return as downloadable text file
        var fileName = $"Contract_{car.Year}_{car.Make}_{car.Model}_{car.SoldDate:yyyyMMdd}.txt";
        var bytes = System.Text.Encoding.UTF8.GetBytes(contractText);
        return File(bytes, "text/plain", fileName);
    }

    private bool CarExists(int id)
    {
        return _context.Cars.Any(e => e.Id == id);
    }
}
