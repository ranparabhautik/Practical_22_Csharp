using EmployeeDAL.Data;
using EmployeeDAL.Mapping;
using EmployeeDAL.Repository;
using EmployeeDAL.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("connString")));

//builder.Services.AddAutoMapper(typeof(EmployeeMapping));

builder.Services.AddAutoMapper(x=> x.AddProfile<EmployeeMapping>());

builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
