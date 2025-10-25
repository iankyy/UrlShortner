using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.Arm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UrlShortnerFinal.Migrations;
using UrlShortnerFinal.Migrations.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<UrlDb>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("api/{longUrlValue}", (string longUrlValue, UrlDb db) => ShortenUrl(longUrlValue, db));

app.MapGet("api/v1/{shortUrl}", (string shortUrl, UrlDb db) => RedirectUrl(shortUrl, db ));

app.Run();

IResult ShortenUrl(string longUrl, UrlDb db)
{
    // There should be a checker for if the given link is an URL or not.
    // check()
    
    var existingurl = db.Urls.FirstOrDefault(u => u.LongUrl == longUrl);
    if (existingurl != null)
    {
        return Results.Ok(existingurl.ShortUrl);
    }

    var newUrl = new Url
    {
        LongUrl = longUrl,
    };

    EntityEntry<Url> status = db.Urls.Add(newUrl);
    
    string encoder = ToBase62(status.Entity.Id);

    status.Entity.ShortUrl = encoder;
    
    db.SaveChanges();
    
    return Results.Ok(newUrl.ShortUrl);
}

IResult RedirectUrl(string shortenUrl, UrlDb db)
{
    var existingUrl = db.Urls.FirstOrDefault(u => u.ShortUrl == shortenUrl );
    if (existingUrl == null)
    {
        return Results.NotFound();
    }
    
    // to correctly work, this little guy NEEDs to be an absoluteURL with http//https
    return Results.Redirect(existingUrl.LongUrl);
}

string ToBase62(int number)
{
    const string Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    string EncondedString = "";
    
    while (number > 0)
    {
        var remainder = number % 62;
        number /= 62;
        EncondedString = $"{EncondedString}{Chars[remainder]}";
    }
    return EncondedString;
}
