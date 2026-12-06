using Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class IdentitySeeder(RoleManager<IdentityRole> roleManager, UserManager<User> _userManager)
    {
        public async Task SeedRolesAsync()
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!await roleManager.RoleExistsAsync("Manager"))
            {
                await roleManager.CreateAsync(new IdentityRole("Manager"));
            }
            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            var user = new User()
            {
                Email = "manager@gmail.com",
                UserName = "manager"
            };
            var result = await _userManager.CreateAsync(user, "manager1A@");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Manager");
            }
        }
    }
}
