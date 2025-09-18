using PruebaSD.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Controllers
builder.Services.AddControllers();

// CORS para Angular
const string corsPolicy = "allow-angular";
builder.Services.AddCors(opt =>
{
    opt.AddPolicy(corsPolicy, p =>
        p.WithOrigins("http://localhost:4200")
         .AllowAnyHeader()
         .AllowAnyMethod());
});

// Connection string
var cs = builder.Configuration.GetConnectionString("PruebaSD");
if (string.IsNullOrWhiteSpace(cs))
    throw new InvalidOperationException("No se encontró la cadena de conexión 'PruebaSD' en appsettings.json");

// DI Infrastructure + Application
builder.Services.AddInfrastructure(cs);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(corsPolicy);
app.MapControllers();

app.Run();
