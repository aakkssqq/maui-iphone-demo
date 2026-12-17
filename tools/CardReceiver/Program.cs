var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5050");

var app = builder.Build();

var uploadsDir = Path.Combine(builder.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsDir);
app.Logger.LogInformation("Uploads folder: {UploadsDir}", uploadsDir);

app.MapGet("/", () => Results.Text("CardReceiver is running. POST /upload to upload a photo."));

app.MapPost("/upload", async (HttpRequest request) =>
{
    if (!request.HasFormContentType)
    {
        return Results.Json(new { ok = false, error = "Expected multipart/form-data." }, statusCode: StatusCodes.Status400BadRequest);
    }

    var form = await request.ReadFormAsync();
    var file = form.Files.FirstOrDefault();
    if (file is null || file.Length == 0)
    {
        return Results.Json(new { ok = false, error = "No file uploaded." }, statusCode: StatusCodes.Status400BadRequest);
    }

    var originalName = Path.GetFileName(file.FileName);
    if (string.IsNullOrWhiteSpace(originalName))
    {
        originalName = "upload.bin";
    }

    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
    var savedName = $"{timestamp}_{originalName}";
    var savedPath = Path.Combine(uploadsDir, savedName);

    // Extremely unlikely with millisecond timestamp, but never overwrite.
    var counter = 1;
    while (File.Exists(savedPath))
    {
        var nameWithoutExt = Path.GetFileNameWithoutExtension(originalName);
        var ext = Path.GetExtension(originalName);
        savedName = $"{timestamp}_{nameWithoutExt}_{counter}{ext}";
        savedPath = Path.Combine(uploadsDir, savedName);
        counter++;
    }

    await using (var stream = File.Create(savedPath))
    {
        await file.CopyToAsync(stream);
    }

    return Results.Json(new { ok = true, file = savedName });
});

app.Run();
