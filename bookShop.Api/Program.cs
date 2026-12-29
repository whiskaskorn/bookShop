using bookShop.Api.Models;
using bookShop.Api.Data;
using bookShop.Api.Errors;
using bookShop.Api.Endpoints;
using bookShop.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

string ConnectionDbString = builder.Configuration.GetValue<string>("ConnectionStrings:DbConnectionString")!;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(ConnectionDbString));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddIdentityCore<User>(o => 
    {
        o.User.RequireUniqueEmail = true;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.SignIn.RequireConfirmedEmail = true;
    }
).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddSignInManager().AddDefaultTokenProviders();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "bookShop";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromDays(1);
    o.SlidingExpiration = true;
    o.LoginPath = "/auth/login";
    o.LogoutPath = "/auth/logout";

});

builder.Services.AddAuthorizationBuilder().AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
builder.Services.AddScoped<MailService>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExeptionHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

await using(var scope = app.Services.CreateAsyncScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new List<string> { "Admin","User"};
    foreach(var role in roles)
    {
        var roleExists = await roleManager.RoleExistsAsync(role);
        if (!roleExists)
        {
            var newRole = new IdentityRole(role);
            await roleManager.CreateAsync(newRole);
        }
    }
}


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

UserEndpoints.MapUserEndpoints(app);
BookEndpoints.MapBookEndpoints(app);
AuthorEndpoints.MapAuthorEndpoints(app);
app.Run();