using Microsoft.AspNetCore.Identity;
using SCA.Infrastructure;
using SCA.Infrastructure.Data;
using SCA.Infrastructure.Identity;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddSca(builder.Configuration);
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(o=>{
    o.Password.RequiredLength=10;o.User.RequireUniqueEmail=true;
    o.Lockout.MaxFailedAccessAttempts=5;
}).AddEntityFrameworkStores<ScaDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{
    o.LoginPath="/Conta/Entrar";o.AccessDeniedPath="/Conta/Negado";
    o.Cookie.HttpOnly=true;o.Cookie.SameSite=SameSiteMode.Lax;
});
builder.Services.AddControllersWithViews(o=>o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
var app=builder.Build();
if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Home/Error");app.UseHsts();app.UseHttpsRedirection();}
app.UseStaticFiles();app.UseRouting();app.UseAuthentication();app.UseAuthorization();
app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");
await app.Services.InicializarSca(app.Configuration);
app.Run();
