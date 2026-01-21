using Microsoft.EntityFrameworkCore;
using ShortenerUrlAPI.Data;
using ShortenerUrlAPI.Dtos;
using ShortenerUrlAPI.Models;
using ShortenerUrlAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BassedConnection"))
);

builder.Services.AddScoped<UrlShorteningService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("api/short", async (
    ShortenedUrlRequest request,
    UrlShorteningService urlService,
    AppDbContext context,
    HttpContext httpContext
) =>
{
    if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
    {
        return Results.BadRequest("The specified URL is invalid");
    }

    var code = await urlService.GenerateCodeAsync();
    var shortenedUrl = new ShortenedUrl
    {
        Id = Guid.NewGuid(),
        LongUrl = request.Url,
        ShortUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/{code}",
        Code = code,
        CreatedAt = DateTime.Now
    };

    await context.ShortenedUrls.AddAsync(shortenedUrl);
    await context.SaveChangesAsync();
    return Results.Ok(shortenedUrl.ShortUrl);
});

app.MapGet("api/{code}", async (
    string code,
    AppDbContext context
) =>
{
    var shortenedUrl = await context.ShortenedUrls.FirstOrDefaultAsync(su => su.Code == code);
    if (shortenedUrl == null)
        return Results.NotFound();

    return Results.Redirect(shortenedUrl.LongUrl);
});

app.Run();