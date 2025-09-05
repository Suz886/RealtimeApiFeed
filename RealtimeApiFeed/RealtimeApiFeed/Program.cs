using RealtimeApiFeed.Components;
using RealtimeApiFeed.Components.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Added for the TestApiController
#region CORS Configuration (for Desktop HTML Client Testing)
// Add CORS service for testing with desktop HTML files
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
#endregion

#region Signal R Configuration
// Add Signal R services
builder.Services.AddSignalR();
#endregion

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Added CORS for TestApiCintroller
#region CORS Middleware (for Desktop HTML Client Testing)
// Enable CORS - allows desktop HTML files to connect
app.UseCors();
#endregion


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(RealtimeApiFeed.Client._Imports).Assembly);

app.MapControllers();

#region Signal R Hubs
// ?? Exempt the hub from antiforgery so /apihub/negotiate works
app.MapHub<ApiActivityHub>("/apihub").DisableAntiforgery();
#endregion


app.Run();
