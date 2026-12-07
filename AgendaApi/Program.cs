using AgendaApi.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IContatoRepository, ContatoRepository>();

// OpenAPI nativo do .NET 10 (já instalado no template)
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Expõe o JSON em /openapi/v1.json
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Agenda API - Portfólio .NET 10")
               .WithTheme(ScalarTheme.DeepSpace);
    }); // UI interativa disponível em /scalar/v1
}

app.UseHttpsRedirection();
app.UseCors("FrontendReact");
app.MapControllers();

app.Run();