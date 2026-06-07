using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var mountPath = builder.Configuration["MOUNT_PATH"] ?? "/mnt/shared";

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ── POST /write ───────────────────────────────────────────────────────────────
// Accepts { "text": "..." } and persists it as a timestamped .txt file on the
// shared Azure File Share.
app.MapPost("/write", ([FromBody] TextPayload payload) =>
    {
        if (string.IsNullOrWhiteSpace(payload.Text))
        {
            return Results.BadRequest(new { error = "The 'text' field must not be empty." });
        }

        try
        {
            Directory.CreateDirectory(mountPath);

            // Timestamped + short GUID suffix ensures unique, sortable filenames
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ");
            var uniquePart = Guid.NewGuid().ToString("N")[..8];
            var fileName = $"{timestamp}_{uniquePart}.txt";
            var filePath = Path.Combine(mountPath, fileName);

            File.WriteAllText(filePath, payload.Text);

            return Results.Created($"/write/{fileName}", new
            {
                message = "File written successfully.",
                filename = fileName
            });
        }
        catch (IOException ex)
        {
            return Results.Problem(
                detail: $"Failed to write file: {ex.Message}",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    })
    .WithName("WriteText");

// ── GET /health ───────────────────────────────────────────────────────────────

app.Run();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "writer-api" }))
    .WithName("Health");

record TextPayload(string Text);