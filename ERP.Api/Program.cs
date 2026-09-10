
using ERP.API.Exceptionn;
using ERP.Application.Auth;
using ERP.Application.Funcionario;
using ERP.Application.Permissao;
using ERP.Application.UnidadeTrabalho;
using ERP.Application.Usuario;
using ERP.Application.ZHelpers.UsuarioLogado;
using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Data.Seed;
using ERP.Infrastructure.DependencyInjection;
using ERP.Infrastructure.Repositories.Funcionario;
using ERP.Infrastructure.Repositories.Permissao;
using ERP.Infrastructure.Repositories.UnidadeTrabalho;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OS.Infrastructure.Data.Seed;
using OS.Infrastructure.Repositories.Usuario;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Identity
builder.Services
    .AddIdentity<UsuarioModel, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

//  registrar as dependencia Autenticação e segurança
builder.Services.AddAutenticacaoSeguranca(builder.Configuration);
// registrar as dependencia dos Repositorys
builder.Services.AddRepositoriesInjection(builder.Configuration);
// registrar as dependencia dos services
builder.Services.AddServiceInjection(builder.Configuration);

// CORS (necessário para o frontend, que roda em outra origem/porta,
// conseguir chamar a API. AllowCredentials exige origem explícita, não pode usar
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // origem do Vite
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // necessário pro cookie httpOnly do refresh token
    });
});


builder.Services.AddHttpContextAccessor();
// JWT
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:SigningKey"]!))
            };
    });

// Autorização
builder.Services.AddAuthorization(options =>
{
    PoliticasPermissao.AdicionarPoliticas(options);
});


// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Digite: Bearer {seu token}"
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });

    options.OrderActionsBy(apiDesc =>
    {
        var controller = apiDesc.ActionDescriptor.RouteValues["controller"];

        var prioridadeVerbo = apiDesc.HttpMethod switch
        {
            "POST" => "1",
            "GET" => "2",
            "PUT" => "3",
            "PATCH" => "4",
            "DELETE" => "5",
            _ => "6"
        };

        return $"{controller}_{prioridadeVerbo}";
    });
});

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

// Seeds
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();


    await context.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<UsuarioModel>>();

    var usuarioRepository = scope.ServiceProvider
        .GetRequiredService<IUsuarioRepository>();

    await RoleSeed.SeedRolesAsync(roleManager);
    await AdminUserSeed.SeedAdminAsync(userManager, usuarioRepository);
    await PermissaoSeed.SeedPermissoesAsync(context);
    //await ParametrosSeed.SeedParamentroAsync(context);

    await EmpresaLojaSeed.SeedAsync(context, userManager);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// UseAuthentication/UseAuthorization para valer nas respostas autenticadas também.
app.UseCors("FrontendDev");


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();