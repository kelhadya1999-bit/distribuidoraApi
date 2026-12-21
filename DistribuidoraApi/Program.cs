using DistribuidoraApi.Data;
using DistribuidoraApi.Mapping;
using DistribuidoraApi.Middlewares;
using DistribuidoraApi.Repositories;
using DistribuidoraApi.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Añadir el servicio
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DistribuidoraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DistribuidoraConnectionString")));

builder.Services.AddScoped<IProductoRepository, SQLProductoRepository>();
builder.Services.AddScoped<ICategoriaRepository, SQLCategoriaRepository>();
builder.Services.AddScoped<IUnidadMedidaRepository, SQLUnidadMedidaRepository>();
builder.Services.AddScoped<IClienteRepository, SQLClienteRepository>();
builder.Services.AddScoped<IProveedorRepository, SQLProveedorRepository>();

builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile).Assembly);

builder.Services.AddScoped<ITipoIvaRepository, SQLTipoIvaRepository>();

builder.Services.AddScoped<IPedidoCompraRepository, SQLPedidoCompraRepository>();
builder.Services.AddScoped<IPedidoVentaRepository, SQLPedidoVentaRepository>();
builder.Services.AddScoped<IMovimientoStockRepository, SQLMovimientoStockRepository>();

builder.Services.AddScoped<IPedidoVentaService, PedidoVentaService>();
builder.Services.AddScoped<IPedidoCompraService, PedidoCompraService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ReglaNegocioExceptionHandler>();
builder.Services.AddExceptionHandler<ErrorGeneralExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();