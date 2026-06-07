using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Read mount path from environment variable; default matches the Container Apps mount
var mountPath = builder.Configuration["MOUNT_PATH"] ?? "/mnt/shared";

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ── GET /read ─────────────────────────────────────────────────────────────────
// Returns the content of the most recently written .txt files from the shared
// Azure File Share. Use the `limit` query parameter to control how many files
// are returned (default 5, max 100).
app.MapGet("/read", ([FromQuery] int limit = 5) =>
    {
        if (limit is < 1 or > 100)
        {
            return Results.BadRequest(new { error = "limit must be between 1 and 100." });
        }

        if (!Directory.Exists(mountPath))
        {
            return Results.Ok(new
            {
                count = 0,
                files = Array.Empty<object>(),
                message = "Mount path not found or not yet populated."
            });
        }

        // Gather .txt files sorted by last-write time, newest first
        var fileEntries = Directory
            .EnumerateFiles(mountPath, "*.txt")
            .Select(path => new FileInfo(path))
            .OrderByDescending(fi => fi.LastWriteTimeUtc)
            .Take(limit)
            .Select(fi =>
            {
                string content;
                try
                {
                    content = File.ReadAllText(fi.FullName);
                }
                catch (IOException ex)
                {
                    content = $"<error reading file: {ex.Message}>";
                }

                return new
                {
                    filename     = fi.Name,
                    modified_at  = fi.LastWriteTimeUtc.ToString("o"),   // ISO 8601
                    content
                };
            })
            .ToList();

        return Results.Ok(new { count = fileEntries.Count, files = fileEntries });
    })
    .WithName("ReadLatest");

// ── GET /health ───────────────────────────────────────────────────────────────
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "reader-api" }))
    .WithName("Health");

app.Run();