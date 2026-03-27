using Microsoft.EntityFrameworkCore;
using ExamenU2.Database;
using ExamenU2.Services.Empleados;
using ExamenU2.Services.Planillas;
using ExamenU2.Services.DetallesPlanilla;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<ExamenDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTransient<IEmpleadoService, EmpleadoService>();
builder.Services.AddTransient<IPlanillaService, PlanillaService>();
builder.Services.AddTransient<IDetallePlanillaService, DetallePlanillaService>();

builder.Services.AddOpenApi();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
