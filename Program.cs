using grow_log.Components;
using grow_log.Data;
using grow_log.Services;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<GrowLogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("growlog")));

builder.Services.AddSingleton<UnitsService>();

builder.Services.Configure<PhotoStorageOptions>(builder.Configuration.GetSection("PhotoStorage"));
builder.Services.AddSingleton<IPhotoStore, FileSystemPhotoStore>();

var app = builder.Build();

await using (var db = await app.Services.GetRequiredService<IDbContextFactory<GrowLogDbContext>>().CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
    await BuiltInDataSeeder.SeedAsync(db);

    if (app.Environment.IsDevelopment())
    {
        await DevDataSeeder.SeedAsync(db);
    }
}

await app.Services.GetRequiredService<UnitsService>().LoadAsync();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/photos/{**key}", async (string key, HttpContext context, IPhotoStore store) =>
{
    if (!new FileExtensionContentTypeProvider().TryGetContentType(key, out var contentType))
    {
        return Results.NotFound();
    }

    var stream = await store.OpenReadAsync(key, context.RequestAborted);
    if (stream is null)
    {
        return Results.NotFound();
    }

    // Keys are unique per upload, so a photo never changes.
    context.Response.Headers.CacheControl = "private, max-age=31536000, immutable";
    return Results.File(stream, contentType);
});
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
