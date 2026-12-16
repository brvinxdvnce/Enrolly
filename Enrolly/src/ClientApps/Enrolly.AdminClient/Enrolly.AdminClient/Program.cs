using Enrolly.AdminClient;
using Enrolly.AdminClient.Services;
using Enrolly.Shared.Logging.Logging;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.AddObservability();

builder.Services.Configure<ServicesSettings>(
    builder.Configuration.GetSection(ServicesSettings.SectionName));

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<JwtCookieHandler>();

builder.Services.AddHttpClient<DictionaryService>((sp, client) => {
    client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<ServicesSettings>>().Value.Dictionary);
}).AddHttpMessageHandler<JwtCookieHandler>();

builder.Services.AddHttpClient<ImportsService>((sp, client) => {
    client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<ServicesSettings>>().Value.Dictionary);
}).AddHttpMessageHandler<JwtCookieHandler>();

builder.Services.AddHttpClient<AccountsService>((sp, client) => {
    client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<ServicesSettings>>().Value.Accounts);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
