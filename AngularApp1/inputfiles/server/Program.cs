using server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<DbService>();

// ✅ Angular URL allow (dev)
builder.Services.AddCors(options =>
{
    options.AddPolicy("cors", p =>
        p.WithOrigins("http://localhost:4200")   // Angular dev server
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("cors");

app.MapControllers();

app.Run();