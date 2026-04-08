using SampleAPI.Models;
using SampleAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Đọc cấu hình từ mục "BookStoreDatabase" trong appsettings.json
builder.Services.Configure<BookStoreDatabaseSettings>(
    builder.Configuration.GetSection("BookStoreDatabase"));

// 2. Đăng ký BooksService dưới dạng Singleton (chỉ tạo 1 instance duy nhất)
builder.Services.AddSingleton<BooksService>();

builder.Services.AddControllers()
    // 3. Cấu hình JSON để giữ nguyên tên thuộc tính (không tự đổi thành camelCase)
    .AddJsonOptions(
        options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

// Các cấu hình mặc định khác cho Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();