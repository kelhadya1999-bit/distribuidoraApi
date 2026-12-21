using DistribuidoraApi.Data;
using DistribuidoraApi.Mapping;
using DistribuidoraApi.Middlewares;
using DistribuidoraApi.Repositories;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//SERVICIOS
// ── Controladores y Swagger ──
// Los enums se envían y reciben como texto ("Borrador", "General"...)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

//PIPELINE (cada petición pasa por estas capas en orden)
// Captura los errores de todas las capas siguientes: tiene que ir la primera
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();