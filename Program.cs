var builder = WebApplication.CreateBuilder(args);

// 1. Thêm dịch vụ Controllers (Quan trọng để nhận diện ContactsController)
builder.Services.AddControllers();

// 2. Cấu hình Swagger (Để bạn có thể test API trực tiếp trên trình duyệt)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Cấu hình CORS (Để trang web HTML gọi được API này)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// 4. Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Vào http://localhost:xxxx/swagger để xem
}

app.UseHttpsRedirection();

// 5. Kích hoạt CORS (Phải đặt trước MapControllers)
app.UseCors("AllowAll");

app.UseAuthorization();

// 6. Ánh xạ các Controller vào đường dẫn API
app.MapControllers();

app.Run();