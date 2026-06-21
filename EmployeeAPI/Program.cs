using EmployeeAPI.Data;
using EmployeeAPI.Filters;
using EmployeeAPI.Mappings;
using EmployeeAPI.Middleware;
using EmployeeAPI.Repositories;
using EmployeeAPI.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartnmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDeptDDRepo, DeptDDRepo>();
builder.Services.AddScoped<IDeptDDService, DeptDDService>();
//builder.Services.AddScoped<LoggingActionFilter>();
builder.Services.AddHttpClient<IWeatherService,
WeatherService>(client =>
{
    client.BaseAddress =
        new Uri(builder.Configuration["WeatherApi:BaseUrl"]);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseRouting();

app.UseMiddleware<LoggingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();

