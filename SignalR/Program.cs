using SignalR.Services;
using SignalR.Hubs;

var builder = WebApplication.CreateBuilder(args);

// 1. Añadir Razor Pages
builder.Services.AddRazorPages();

// 2. Añadir SignalR
builder.Services.AddSignalR();

// 3. Añadir Background Service para el Dashboard
builder.Services.AddHostedService<ServerMonitorService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

// 4. Mapear los Hubs de SignalR
app.MapHub<ChatHub>("/chatHub");
app.MapHub<DashboardHub>("/dashboardHub");

app.Run();