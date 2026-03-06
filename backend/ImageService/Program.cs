using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;
using Microsoft.EntityFrameworkCore;
using ImageService.Data;
using ImageService.Repositories;
using ImageService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add DbContext
builder.Services.AddDbContext<ImageDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure AWS Services
builder.Services.AddAWSService<IAmazonS3>(new AWSOptions
{
    Region = Amazon.RegionEndpoint.GetBySystemName(builder.Configuration["AWS:Region"]),
    Credentials = new Amazon.Runtime.BasicAWSCredentials(
        builder.Configuration["AWS:AccessKey"],
        builder.Configuration["AWS:SecretKey"]
    )
});

// Register FileService
builder.Services.AddScoped<IFileService>(sp =>
{
    var s3Client = sp.GetRequiredService<IAmazonS3>();
    var bucketName = builder.Configuration["AWS:BucketName"]; // Bucket name from appsettings.json
    return new AwsS3FileService(s3Client, bucketName);
});

// builder.Services.AddScoped<IFileService>(sp =>
// {
//     var s3Client = sp.GetRequiredService<IAmazonS3>();
//     var logger = sp.GetRequiredService<ILogger<AwsS3FileService>>();
//     return new AwsS3FileService(s3Client, builder.Configuration, logger);
// });

// Add other services
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<IImageService, ImageService.Services.ImageService>();

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
