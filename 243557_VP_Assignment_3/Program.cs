using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _243557_VP_Assignment_3.Data;
using _243557_VP_Assignment_3.Models; // Added to access EmployeeModel

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity Configuration with Roles
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- ROLE & ADMIN SEEDING LOGIC ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var context = services.GetRequiredService<ApplicationDbContext>();

    // A. Ensure Roles Exist
    string[] roleNames = { "Admin", "Employee" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // B. Create Default Admin Identity User
    var adminEmail = "admin@technova.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // C. Create Admin Employee Profile (Linking Identity to Business Table)
    // This ensures the Admin shows up in the "Manage Employees" list
    var adminProfile = await context.Employees.FirstOrDefaultAsync(e => e.Email == adminEmail);
    if (adminProfile == null)
    {
        context.Employees.Add(new EmployeeModel
        {
            Name = "System Administrator",
            Email = adminEmail,
            CNIC = "00000-0000000-0", // Unique placeholder for Admin
            Department = "IT / Administration",
            Designation = "Super User",
            IsActive = true,
            IdentityUserId = adminUser.Id // Link to the Identity account we just created
        });
        await context.SaveChangesAsync();
    }
}

// --- MIDDLEWARE ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();