using CarMarketplace.Models;
using CarMarketplace.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace CarMarketplace.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Seed Roles
        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed Admin User
        var adminEmail = "admin@carmarket.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Admin User",
                PhoneNumber = "1234567890",
                City = "Admin City"
            };
            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed Regular User
        var userEmail = "user@test.com";
        var regularUser = await userManager.FindByEmailAsync(userEmail);
        if (regularUser == null)
        {
            regularUser = new ApplicationUser
            {
                UserName = userEmail,
                Email = userEmail,
                EmailConfirmed = true,
                FullName = "Test User",
                PhoneNumber = "0987654321",
                City = "User City"
            };
            var result = await userManager.CreateAsync(regularUser, "User123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(regularUser, "User");
            }
        }

        // Seed Sample Cars
        if (!context.Cars.Any())
        {
            var admin = await userManager.FindByEmailAsync(adminEmail);
            var user = await userManager.FindByEmailAsync(userEmail);

            if (admin != null && user != null)
            {
                var cars = new List<Car>
                {
                    new Car
                    {
                        Make = "Toyota",
                        Model = "Camry",
                        Year = 2020,
                        Price = 25000,
                        Mileage = 30000,
                        Description = "Reliable sedan, great condition.",
                        Location = "New York",
                        Status = CarStatus.Active,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-10)
                    },
                    new Car
                    {
                        Make = "Honda",
                        Model = "Civic",
                        Year = 2019,
                        Price = 20000,
                        Mileage = 45000,
                        Description = "Fuel efficient and sporty.",
                        Location = "Los Angeles",
                        Status = CarStatus.Active,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-5)
                    },
                    new Car
                    {
                        Make = "Ford",
                        Model = "Mustang",
                        Year = 2022,
                        Price = 45000,
                        Mileage = 10000,
                        Description = "American muscle, V8 engine.",
                        Location = "Chicago",
                        Status = CarStatus.Active,
                        IsFeatured = true,
                        SellerId = admin.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-2)
                    },
                    new Car
                    {
                        Make = "Tesla",
                        Model = "Model 3",
                        Year = 2023,
                        Price = 50000,
                        Mileage = 5000,
                        Description = "Electric future, autopilot included.",
                        Location = "San Francisco",
                        Status = CarStatus.Active,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow
                    },
                    new Car
                    {
                        Make = "BMW",
                        Model = "X5",
                        Year = 2021,
                        Price = 60000,
                        Mileage = 25000,
                        Description = "Luxury SUV, all features.",
                        Location = "Miami",
                        Status = CarStatus.Active,
                        SellerId = admin.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-20)
                    },
                    new Car
                    {
                        Make = "Chevrolet",
                        Model = "Corvette",
                        Year = 2024,
                        Price = 80000,
                        Mileage = 1000,
                        Description = "Brand new sports car.",
                        Location = "Dallas",
                        Status = CarStatus.Active,
                        IsFeatured = true,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-1)
                    },
                    new Car
                    {
                        Make = "Audi",
                        Model = "A4",
                        Year = 2018,
                        Price = 22000,
                        Mileage = 60000,
                        Description = "Comfortable ride, premium interior.",
                        Location = "Seattle",
                        Status = CarStatus.Sold,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-30)
                    },
                    new Car
                    {
                        Make = "Mercedes-Benz",
                        Model = "C-Class",
                        Year = 2019,
                        Price = 35000,
                        Mileage = 40000,
                        Description = "Elegant and powerful.",
                        Location = "Boston",
                        Status = CarStatus.Active,
                        SellerId = admin.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-15)
                    },
                    new Car
                    {
                        Make = "Subaru",
                        Model = "Outback",
                        Year = 2020,
                        Price = 28000,
                        Mileage = 35000,
                        Description = "Great for outdoors, AWD.",
                        Location = "Denver",
                        Status = CarStatus.Active,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-8)
                    },
                    new Car
                    {
                        Make = "Jeep",
                        Model = "Wrangler",
                        Year = 2021,
                        Price = 40000,
                        Mileage = 20000,
                        Description = "Off-road ready.",
                        Location = "Phoenix",
                        Status = CarStatus.Suspended,
                        SellerId = user.Id,
                        CreatedDate = DateTime.UtcNow.AddDays(-12)
                    }
                };

                AttachSampleImages(cars, serviceProvider);

                await context.Cars.AddRangeAsync(cars);
                await context.SaveChangesAsync();
            }
        }
    }

    // Sample photos shipped in wwwroot/images/cars, keyed by "Make|Model".
    private static readonly Dictionary<string, string[]> SampleImages = new()
    {
        ["Toyota|Camry"] = new[]
        {
            "a92393a4-3400-4014-8180-b7643639423f.webp",
            "47498267-185a-4df7-9aca-93917a924d7b.webp",
            "e30ecf52-0c04-4716-8744-b6431a2aca28.webp"
        },
        ["Honda|Civic"] = new[] { "089a4ed4-a56b-4ac3-872d-fc9b36eecd94.webp" },
        ["Ford|Mustang"] = new[] { "7257ddf0-3114-4a4e-a770-d35de991632e.webp" },
        ["Tesla|Model 3"] = new[] { "cae1e367-c020-44d0-b5d7-01140966bce9.webp" },
        ["BMW|X5"] = new[] { "a138d7c8-a7ff-4242-b4d2-cf84724e66fe.webp" },
        ["Chevrolet|Corvette"] = new[] { "25410193-1fdb-4eba-8eaf-8015ab79a0d1.webp" },
        ["Audi|A4"] = new[] { "2d0e4ea1-a96a-48ad-806a-ce19a698e0c5.webp" },
        ["Mercedes-Benz|C-Class"] = new[] { "b4336370-ee0c-4f10-aae0-c188178792fb.webp" },
        ["Subaru|Outback"] = new[] { "0e95ffd8-0db9-4631-9698-4461127c6da7.webp" },
        ["Jeep|Wrangler"] = new[] { "7df6fd62-3517-448f-91af-7e85cf86f905.webp" }
    };

    private static void AttachSampleImages(IEnumerable<Car> cars, IServiceProvider serviceProvider)
    {
        var env = serviceProvider.GetService<IWebHostEnvironment>();
        if (env?.WebRootPath == null) return;

        var imageFolder = Path.Combine(env.WebRootPath, "images", "cars");
        foreach (var car in cars)
        {
            if (!SampleImages.TryGetValue($"{car.Make}|{car.Model}", out var files)) continue;

            foreach (var file in files.Where(f => File.Exists(Path.Combine(imageFolder, f))))
            {
                car.Images.Add(new CarImage
                {
                    ImageUrl = "/images/cars/" + file,
                    IsMainImage = car.Images.Count == 0
                });
            }
        }
    }
}
