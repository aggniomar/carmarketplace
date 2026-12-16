using CarMarketplace.Data;
using CarMarketplace.Models;
using CarMarketplace.Models.Enums;
using CarMarketplace.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            TotalCars = await _context.Cars.CountAsync(),
            ActiveCars = await _context.Cars.CountAsync(c => c.Status == CarStatus.Active),
            SoldCars = await _context.Cars.CountAsync(c => c.Status == CarStatus.Sold),
            SuspendedCars = await _context.Cars.CountAsync(c => c.Status == CarStatus.Suspended),
            TotalUsers = await _userManager.Users.CountAsync()
        };
        return View(model);
    }

    public async Task<IActionResult> ManageUsers()
    {
        var users = await _userManager.Users.Include(u => u.CarsForSale).ToListAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(ManageUsers));
        }

        // Cars bought by this user: the Buyer FK is Restrict, so detach the buyer
        // first. The car stays sold and keeps its SoldDate.
        var boughtCars = await _context.Cars.Where(c => c.BuyerId == user.Id).ToListAsync();
        foreach (var car in boughtCars)
        {
            car.BuyerId = null;
        }

        // Image files of the cars this user is selling (the rows are removed by cascade delete).
        var imagePaths = await _context.CarImages
            .Where(i => i.Car.SellerId == user.Id)
            .Select(i => i.ImageUrl)
            .ToListAsync();

        await _context.SaveChangesAsync();

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            TempData["Error"] = "Could not delete user: " + string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(ManageUsers));
        }

        foreach (var url in imagePaths)
        {
            var path = Path.Combine(_webHostEnvironment.WebRootPath, url.TrimStart('/'));
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
        }

        TempData["Success"] = $"User {user.Email} was deleted.";
        return RedirectToAction(nameof(ManageUsers));
    }

    public async Task<IActionResult> ManageCars()
    {
        var cars = await _context.Cars.Include(c => c.Seller).ToListAsync();
        return View(cars);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFeature(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
            car.IsFeatured = !car.IsFeatured;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageCars));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuspendCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
            car.Status = car.Status == CarStatus.Suspended ? CarStatus.Active : CarStatus.Suspended;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageCars));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCar(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageCars));
    }
}
