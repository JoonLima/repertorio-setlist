using Microsoft.EntityFrameworkCore;
using Repertorio.Api.Application.Interfaces;
using Repertorio.Api.Application.Services;
using Repertorio.Api.AutoMapper;
using Repertorio.Api.Infrastructure.Data.Context;
using Repertorio.Api.Infrastructure.Interfaces;
using Repertorio.Api.Repositories.Musicas;
using Repertorio.Api.Repositories.Setlists;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MusicaProfile));

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisablePreparedStatements", true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IMusicaRepository, MusicaRepository>();
builder.Services.AddScoped<IMusicaService, MusicaService>();
builder.Services.AddScoped<ISetlistRepository, SetlistRepository>();
builder.Services.AddScoped<ISetlistService, SetlistService>();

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
