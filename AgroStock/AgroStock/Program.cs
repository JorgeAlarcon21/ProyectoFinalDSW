using AgroStock.Services;
using AgroStock.Services;using AgroStock.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1. BASE DE DATOS
// =============================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró DefaultConnection.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// =============================================
// 2. ASP.NET IDENTITY
// =============================================

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorization();

// =============================================
// 3. MVC Y RAZOR PAGES
// =============================================

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<SalidaService>();

var app = builder.Build();

// =============================================
// 4. CREAR ROLES Y ADMINISTRADOR
// =============================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<UserManager<ApplicationUser>>();

    // Crear roles automáticamente
    string[] roles =
    {
    "Administrador",
    "Usuario"
};

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                    result.Errors.Select(e => e.Description)));
            }
        }
    }

    // =========================================
    // CREAR ADMINISTRADOR
    // =========================================

    var adminEmail = app.Configuration["AdminUser:Email"];
    var adminPassword = app.Configuration["AdminUser:Password"];

    if (string.IsNullOrWhiteSpace(adminEmail) ||
        string.IsNullOrWhiteSpace(adminPassword))
    {
        throw new InvalidOperationException(
            "Faltan las credenciales del administrador.");
    }

    var admin = await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(
            admin, adminPassword);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                createResult.Errors.Select(e => e.Description)));
        }
    }

    // Asignar Administrador
    if (!await userManager.IsInRoleAsync(
        admin, "Administrador"))
    {
        var result = await userManager.AddToRoleAsync(
            admin, "Administrador");

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                result.Errors.Select(e => e.Description)));
        }
    }

    // =========================================
    // ASIGNAR USUARIO A CUENTAS SIN ROL
    // =========================================

    var existingUsers = await userManager.Users.ToListAsync();

    foreach (var existingUser in existingUsers)
    {
        var assignedRoles = await userManager.GetRolesAsync(existingUser);

        if (assignedRoles.Count == 0)
        {
            var result = await userManager.AddToRoleAsync(
                existingUser, "Usuario");

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                    result.Errors.Select(e => e.Description)));
            }
        }
    }
}

// =============================================
// 5. PIPELINE HTTP
// =============================================

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// =============================================
// 6. RUTAS
// =============================================

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// =============================================
// 7. INICIAR
// =============================================

app.Run();