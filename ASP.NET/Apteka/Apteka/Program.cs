using Apteka.EF_core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//* 1
string? connection = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<ApplicatiobDbContext>(options => options.UseSqlServer(connection));

//* 2
builder.Services.AddCors();

//=====================================================================================

var app = builder.Build();

//* 3
app.UseCors(options => options.WithOrigins("http://localhost:5173")
    .AllowAnyMethod()
    .AllowAnyHeader());

//* 4
//app.UseStaticFiles(new StaticFileOptions()
//{
//    FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "Images")),
//    RequestPath = "/Images"
//});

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
