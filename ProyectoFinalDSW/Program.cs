using ProyectoFinalDSW.Repositorio.DAO;
using ProyectoFinalDSW.Repositorio.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Agregar la inyección de dependencias
builder.Services.AddScoped<IUsuario, usuarioDAO>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
