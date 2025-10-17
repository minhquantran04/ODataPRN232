using JobAPI;
using JobAPI.Data;
using JobAPI.DTOs;
using JobAPI.Repository;
using JobAPI.Service;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

var odataBuilder = new ODataConventionModelBuilder();
odataBuilder.EntitySet<JobReadDto>("Jobs");

builder.Services.AddControllers(options =>
{
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
    options.OutputFormatters.Add(new CsvOutputFormatter());
})
.AddXmlSerializerFormatters()
.AddOData(opt =>
{
    opt.AddRouteComponents("odata", odataBuilder.GetEdmModel())
       .Filter()
       .Select()
       .OrderBy()
       .Expand()
       .Count()
       .SetMaxTop(100);
});


builder.Services.AddDbContext<JobDbContext>(o =>
{
    o.UseSqlServer(builder.Configuration.GetConnectionString("Slot2APIContext"));
});

// Register services
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddScoped<ExceptionHandler>();

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", c =>
    {
        c.AllowAnyOrigin()
         .AllowAnyMethod()
         .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandler>();
app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
