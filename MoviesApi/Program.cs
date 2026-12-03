using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Mapping;
using MoviesApi.Repositories;
using MoviesApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MoviesApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MoviesApiContext")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddAutoMapper(_ => { }, typeof(MappingProfile));
builder.Services.AddControllers();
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
