var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.MapGet("/", () => "Hello from .NET Azure API");
app.MapPost("/upload", async (HttpRequest request) =>
{
    var connectionString = Environment.GetEnvironmentVariable("AZURE_CONNECTION_STRING");
    var containerName = "uploads";

    var blobServiceClient = new Azure.Storage.Blobs.BlobServiceClient(connectionString);
    var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

    var form = await request.ReadFormAsync();
    var file = form.Files["file"];

    if (file == null)
        return Results.BadRequest("No file uploaded.");

    var blobClient = containerClient.GetBlobClient(file.FileName);

    using (var stream = file.OpenReadStream())
    {
        await blobClient.UploadAsync(stream);
    }

    return Results.Ok($"File {file.FileName} uploaded successfully.");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
