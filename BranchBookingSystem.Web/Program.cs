using BranchBookingSystem.Web.Configuration;
using BranchBookingSystem.Web.Services;
using BranchBookingSystem.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

//builder.Services.AddHttpClient<IBookingApiService, BookingApiService>(client =>
//{
//    client.BaseAddress = new Uri("https://localhost:5001/"); // your API base URL
//});
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

builder.Services.AddHttpClient<IBookingApiService, BookingApiService>((sp, client) =>
{
	var settings = sp.GetRequiredService<IOptions<ApiSettings>>().Value;
	client.BaseAddress = new Uri(settings.BaseUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapControllers();

app.Run();
