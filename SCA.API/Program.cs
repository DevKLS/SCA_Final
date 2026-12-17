using Microsoft.AspNetCore.Identity;
using SCA.Infrastructure;
using SCA.Infrastructure.Data;
using SCA.Infrastructure.Identity;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddSca(builder.Configuration);
builder.Services.AddIdentityCore<ApplicationUser>(o=>{o.User.RequireUniqueEmail=true;o.Password.RequiredLength=10;})
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<ScaDbContext>().AddSignInManager();
builder.Services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{
    o.AddSecurityDefinition("Bearer",new Microsoft.OpenApi.OpenApiSecurityScheme{
        Type=Microsoft.OpenApi.SecuritySchemeType.Http,Scheme="bearer",BearerFormat="opaque",
        Description="Cole o accessToken retornado por POST /api/login."
    });
    o.AddSecurityRequirement(doc=>new Microsoft.OpenApi.OpenApiSecurityRequirement{
        [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer",doc)]=[]
    });
});
var app=builder.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
else {app.UseHsts();app.UseHttpsRedirection();}
app.UseAuthentication();app.UseAuthorization();
app.MapControllers();
await app.Services.InicializarSca(app.Configuration);
app.Run();
