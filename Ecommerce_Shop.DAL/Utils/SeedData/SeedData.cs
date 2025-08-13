using Ecommerce_Shop.DAL.Data;
using Ecommerce_Shop.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.DAL.Utils.SeedData
{
    public class SeedData : ISeedData
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public SeedData(ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }



        public async Task IdentityDataSeedingAsync()
        {
            if (!await _roleManager.Roles.AnyAsync())
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
                await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await _roleManager.CreateAsync(new IdentityRole("Customer"));

            }

            if (!await _userManager.Users.AnyAsync())
            {
                var user1 = new ApplicationUser()
                {
                    Email = "Abd@gmail.com",
                    FullName = "Abd Amayrah",
                    PhoneNumber = "0597612889",
                    UserName = "AbdAmy",
                    city = "Hebron",
                    Street = "Default Street",
                    EmailConfirmed = true

                };

                var user2 = new ApplicationUser()
                {
                    Email = "Ali@gmail.com",
                    FullName = "Ali Amayrah",
                    PhoneNumber = "0597612887",
                    UserName = "AliAmy",
                    city = "Hebron",
                    Street = "Default Street",
                    EmailConfirmed = true
                };
                var user3 = new ApplicationUser()
                {
                    Email = "Ahmad@gmail.com",
                    FullName = "Ahmad Amayrah",
                    PhoneNumber = "0597612888",
                    UserName = "AhmadAmy",
                    city = "Hebron",
                    Street = "Default Street",
                    EmailConfirmed = true

                };

                var user4 = new ApplicationUser()
                {
                    Email = "Abd.Amayrah@gmail.com",
                    FullName = "Abd Amayrah",
                    PhoneNumber = "0597612889",
                    UserName = "AbdAmy",
                    city = "Hebron",
                    Street = "Default Street",
                    EmailConfirmed = true

                };
                await _userManager.CreateAsync(user1, "Abd.123456789");
                await _userManager.CreateAsync(user2, "Abd.123456789");
                await _userManager.CreateAsync(user3, "Abd.123456789");
                await _userManager.CreateAsync(user4, "Abd.123456789");



                await _userManager.AddToRoleAsync(user1, "SuperAdmin");
                await _userManager.AddToRoleAsync(user2, "Admin");
                await _userManager.AddToRoleAsync(user3, "Customer");
                await _userManager.AddToRoleAsync(user3, "Admin");





            }

            await _context.SaveChangesAsync();

        }


        public async Task SeedingDataAsync()
        {
            if ((await _context.Database.GetPendingMigrationsAsync()).Any())
            {
                await _context.Database.MigrateAsync();
            }

            if (!await _context.Categories.AnyAsync())
            {
                await _context.Categories.AddRangeAsync(
                      new Category { Name = "PC" },
                      new Category { Name = "Clothes" },
                      new Category { Name = "Mobiles" }

                      );
            }
            if (!await _context.Brands.AnyAsync())
            {
                await _context.Brands.AddRangeAsync(
                      new Brand { Name = "Samsung" },
                      new Brand { Name = "Apple" },
                      new Brand { Name = "Razor" }

                      );
            }

            await _context.SaveChangesAsync();


        }




        public static async Task SeedAdminUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string adminEmail = "Abd.Amayrah2003@gmail.com";
            string adminPassword = "Abd.123456";

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true // نخليه مفعّل مباشرة
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}



        
    
