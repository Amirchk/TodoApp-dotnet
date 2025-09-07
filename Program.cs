using MyBlazorApp.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 

// Add HttpClient service for Blazor Server with base address
builder.Services.AddHttpClient("", client =>
{
    // Set the base address to the current application's URL
    client.BaseAddress = new Uri("http://localhost:5298/"); // Update this to match your app's URL
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add this line before app.Run() to map the controller routes.
app.MapControllers(); 

app.Run();