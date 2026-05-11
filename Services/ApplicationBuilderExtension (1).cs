using ASPzaMastilo.Data;
using Microsoft.AspNetCore.Identity;


namespace ASPzaMastilo.Services
{
    public static class ApplicationBuilderExtension
    {
        public static async Task<IApplicationBuilder> PrepareDataBase(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var services = scope.ServiceProvider;

            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var userManager = services.GetRequiredService<UserManager<Client>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                //Sazdavane na roles
                await SeedRolesAsync(roleManager);
                //sazdavane na SUPER ADMIN s vsi4kite mu roli
                await SeedSuperAdminAsync(userManager);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "An error occurred seeding the DB.");
            }

            return app;
        }
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            //foreach (var role in Enum.GetValues(Roles))
            //{
            //                    var roleExist = await roleManager.RoleExistsAsync(role); 
            //    if (!roleExist)
            //    { }
            //}
           
                //Seed Roles
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("User"));
                await roleManager.CreateAsync(new IdentityRole("Guest"));
        }
        //public static async Task SeedSuperAdminAsync(UserManager<Client> userManager)
        //{
        //    // Find the user by email
        //    var user = await userManager.FindByEmailAsync("superadmin@gmail.com");

        //    if (user != null)
        //    {
        //        // If the user exists, forcibly reset the password
        //        await userManager.RemovePasswordAsync(user);
        //        await userManager.AddPasswordAsync(user, "123!@#Qwe");
        //    }
        //    else
        //    {
        //        // If the user does not exist, create them
        //        var defaultUser = new Client
        //        {
        //            UserName = "superadmin",
        //            Email = "superadmin@gmail.com",
        //            FirstName = "ivan",
        //            LastName = "ivanov",
        //            PhoneNumber = "0899999999",
        //            EmailConfirmed = true,
        //            PhoneNumberConfirmed = true
        //        };

        //        var result = await userManager.CreateAsync(defaultUser, "123!@#Qwe");
        //        if (result.Succeeded)
        //        {
        //            await userManager.AddToRoleAsync(defaultUser, "Admin");
        //        }
        //    }
        //}

        //public static async Task SeedSuperAdminAsync(UserManager<Client> userManager)
        //{
        //    //Seed Default User
        //    var defaultUser = new Client
        //    {
        //        UserName = "superadmin",
        //        Email = "superadmin@gmail.com",
        //        FirstName = "ivan",
        //        LastName = "ivanov",
        //        PhoneNumber = "0899999999",
        //        EmailConfirmed = true,
        //        PhoneNumberConfirmed = true
        //    };

        //    var user = await userManager.FindByEmailAsync(defaultUser.Email);
        //    if (user == null)
        //    {
        //        var result = await userManager.CreateAsync(defaultUser, "SuperAdmin123!@#");
        //        if (result.Succeeded)
        //        {
        //            await userManager.AddToRoleAsync(defaultUser, "Admin");
        //            //await userManager.AddToRoleAsync(defaultUser, Roles.Guest.ToString());
        //            //await userManager.AddToRoleAsync(defaultUser, Roles.User.ToString());                    
        //        }
        //    }
        //}

        public static async Task SeedSuperAdminAsync(UserManager<Client> userManager)
        {
            var email = "superadmin@gmail.com";
            var newPassword = "SuperAdmin123!@#"; // <-- Set your new password here

            var user = await userManager.FindByEmailAsync(email);

            if (user != null)
            {
                // Remove old password (if any) and set the new one
                var removeResult = await userManager.RemovePasswordAsync(user);
                if (removeResult.Succeeded)
                {
                    await userManager.AddPasswordAsync(user, newPassword);
                }
                // Optionally, ensure the user is in the Admin role
                if (!await userManager.IsInRoleAsync(user, "Admin"))
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
            else
            {
                // Create the user if not exists
                var defaultUser = new Client
                {
                    UserName = "superadmin",
                    Email = email,
                    FirstName = "ivan",
                    LastName = "ivanov",
                    PhoneNumber = "0899999999",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };

                var result = await userManager.CreateAsync(defaultUser, newPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(defaultUser, "Admin");
                }
            }
        }
    }
    }
