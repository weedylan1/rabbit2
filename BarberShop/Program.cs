using BarberShop.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<BarberShopState>();
builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<CustomerProducer>();
builder.Services.AddHostedService<BarberQueueProcessor>();

var app = builder.Build();

app.Services.GetRequiredService<CustomerProducer>(); 

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
