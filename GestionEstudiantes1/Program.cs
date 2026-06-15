using GestionEstudiantes1.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Registrar módulo de estudiantes
builder.Services.AddEstudiantesModule();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Crear carpeta Data automáticamente
var dataPath = Path.Combine(
    app.Environment.ContentRootPath,
    "Data");

if (!Directory.Exists(dataPath))
{
    Directory.CreateDirectory(dataPath);
}

app.Run();