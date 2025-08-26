using BoldSign.Api;
using BoldSignForReal.Components;
using BoldSignForReal.Services;
using Syncfusion.Blazor;
using Microsoft.Extensions.Caching.Memory;


var builder = WebApplication.CreateBuilder(args);

// Add BoldSign services
var apiKey = "OGY1YzMwM2QtOGM3NS00MDkzLWIyZGUtMDVlNDJmNDcwYWMz";
var apiClient = new ApiClient("https://api.boldsign.com/", apiKey);
builder.Services.AddSingleton(apiClient);
builder.Services.AddSingleton(new DocumentClient(apiClient));
builder.Services.AddSingleton(new TemplateClient(apiClient));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(o => { o.MaximumReceiveMessageSize = 102400000; });

builder.Services.AddSyncfusionBlazor();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<DocumentListService>();
builder.Services.AddScoped<TemplateListService>();

var app = builder.Build();

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXlec3RcRGJdVkx3WUZWYE4=");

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

app.Run();
