using Microsoft.OpenApi.Models;
using Project.Repository.Interfaces;
using Project.Repository.Repositories;
using Project.Service.Interfaces;
using Project.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CEP API",
        Version = "v1",
        Description = "API para consultar CEP via ViaCEP"
    });
});

// Injeção de dependências
builder.Services.AddHttpClient<ICepRepository, CepRepository>();
builder.Services.AddScoped<ICepService, CepService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CEP API V1");
        c.RoutePrefix = "swagger"; // /swagger
    });
}

// opcional: comentar se quiser evitar warning de https
// app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
