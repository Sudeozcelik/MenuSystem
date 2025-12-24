using SignalR.BusinessLayer.Abstract;
using SignalR.BusinessLayer.Concrete;
using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.EntityFramework;
using SignalR.Api.Hubs;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 1. CORS AYARLARI (WebUI'ýn baðlanabilmesi için ÝZÝN)
// ---------------------------------------------------------
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed((host) => true) // Localhost'tan gelen herkese kapýyý aç
               .AllowCredentials();
    });
});

// ---------------------------------------------------------
// 2. SIGNALR VE CONTROLLER EKLEME
// ---------------------------------------------------------
builder.Services.AddSignalR();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Ýliþkili tablolarda sonsuz döngü hatasýný önlemek için
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// Swagger (API testi için)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------------------------------------------------------
// 3. DEPENDENCY INJECTION (Veritabaný ve Servis Baðlantýlarý)
// ---------------------------------------------------------
builder.Services.AddDbContext<SignalRContext>();

// --- Masa Ýþlemleri (MenuTable) ---
builder.Services.AddScoped<IMenuTableService, MenuTableManager>();
builder.Services.AddScoped<IMenuTableDal, EfMenuTableDal>();

// --- Sepet Ýþlemleri (Basket) ---
builder.Services.AddScoped<IBasketService, BasketManager>();
builder.Services.AddScoped<IBasketDal, EfBasketDal>();

// --- Sipariþ Ýþlemleri (Order) ---
builder.Services.AddScoped<IOrderService, OrderManager>();
builder.Services.AddScoped<IOrderDal, EfOrderDal>();

// --- Sipariþ Detaylarý (OrderDetail) ---
builder.Services.AddScoped<IOrderDetailService, OrderDetailManager>();
builder.Services.AddScoped<IOrderDetailDal, EfOrderDetailDal>();

// --- Ürün Ýþlemleri (Product) ---
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddScoped<IProductDal, EfProductDal>();

// --- Kategori Ýþlemleri (Category) ---
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();

// --- Rezervasyon Ýþlemleri (Booking) ---
builder.Services.AddScoped<IBookingService, BookingManager>();
builder.Services.AddScoped<IBookingDal, EfBookingDal>();

// --- Hakkýmýzda Kýsmý (About) ---
builder.Services.AddScoped<IAboutService, AboutManager>();
builder.Services.AddScoped<IAboutDal, EfAboutDal>();

// Bildirim Sistemi (Notification)
builder.Services.AddScoped<INotificationService, NotificationManager>();
builder.Services.AddScoped<INotificationDal, EfNotificationDal>();

var app = builder.Build();

// ---------------------------------------------------------
// 4. UYGULAMA ÇALIÞMA SIRASI (Pipeline)
// ---------------------------------------------------------

// Geliþtirme ortamýndaysak Swagger'ý aç
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS politikasýný devreye al (ÇOK ÖNEMLÝ - WebUI buradan geçecek)
app.UseCors("CorsPolicy");

app.UseHttpsRedirection();
app.UseAuthorization();

// Controller'larý haritala
app.MapControllers();

// SignalR Hub'ýný haritala (WebUI buraya baðlanacak)
app.MapHub<SignalRHub>("/SignalRHub");

app.Run();