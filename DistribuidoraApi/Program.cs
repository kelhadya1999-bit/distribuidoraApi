using DistribuidoraApi.Data;
using DistribuidoraApi.Mapping;
using DistribuidoraApi.Middlewares;
using DistribuidoraApi.Repositories;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//SERVICIOS
// ── Controladores y Swagger ──
// Los enums se envían y reciben como texto ("Borrador", "General"...)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
//protejer los endpoints por rol
builder.Services.AddSwaggerGen(options =>
{
    // Esquema de seguridad: token JWT en la cabecera Authorization
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega aquí solo el token, sin la palabra 'Bearer'."
    });

    // Aplicar ese esquema a la API (Swagger enviará el token en cada petición)
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
//CORS: orígenes que pueden llamar a la API (el frontend Angular) ──
var origenesPermitidos = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(origenesPermitidos)
              .AllowAnyHeader()     // incluida la cabecera Authorization con el token
              .AllowAnyMethod());   // GET, POST, PUT, DELETE...
});

// ── Base de datos ──
// Contexto de negocio (productos, pedidos, stock...)
builder.Services.AddDbContext<DistribuidoraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DistribuidoraConnectionString")));

// Contexto de Identity (usuarios y roles, en la misma base de datos)
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DistribuidoraConnectionString")));

// ── Identity ──
builder.Services.AddDataProtection();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
});

// ── Autenticación JWT ──
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta la clave 'Jwt:Key' (configúrala en User Secrets).");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)   // margen de reloj al comprobar la caducidad
        };
    });

// Servicio que genera los tokens
builder.Services.AddScoped<ITokenService, TokenService>();

// ── Repositorios ──
builder.Services.AddScoped<IProductoRepository, SQLProductoRepository>();
builder.Services.AddScoped<ICategoriaRepository, SQLCategoriaRepository>();
builder.Services.AddScoped<IUnidadMedidaRepository, SQLUnidadMedidaRepository>();
builder.Services.AddScoped<ITipoIvaRepository, SQLTipoIvaRepository>();
builder.Services.AddScoped<IClienteRepository, SQLClienteRepository>();
builder.Services.AddScoped<IProveedorRepository, SQLProveedorRepository>();
builder.Services.AddScoped<IPedidoVentaRepository, SQLPedidoVentaRepository>();
builder.Services.AddScoped<IPedidoCompraRepository, SQLPedidoCompraRepository>();
builder.Services.AddScoped<IMovimientoStockRepository, SQLMovimientoStockRepository>();

// ── Servicios de negocio ──
builder.Services.AddScoped<IPedidoVentaService, PedidoVentaService>();
builder.Services.AddScoped<IPedidoCompraService, PedidoCompraService>();

// ── AutoMapper ──
builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile).Assembly);

// ── Gestión global de errores (ProblemDetails) ──
// El orden importa: primero el de negocio, después el general
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ReglaNegocioExceptionHandler>();
builder.Services.AddExceptionHandler<ErrorGeneralExceptionHandler>();

var app = builder.Build();

// Crear el administrador inicial (si no existe)
await SeedIdentity.CrearAdminInicialAsync(app.Services, app.Configuration);

//PIPELINE (cada petición pasa por estas capas en orden)
// Captura los errores de todas las capas siguientes: tiene que ir la primera
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();   // ¿quién eres? (lee y valida el token)
app.UseAuthorization();    // ¿qué puedes hacer? (comprueba los roles)

app.UseAuthorization();

app.MapControllers();

app.Run();