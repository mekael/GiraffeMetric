using Coravel;
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using GiraffeMetric.Server.Features;
using GiraffeMetric.Server.Features.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Serilog;
using Serilog.Filters;




Console.Write(ConsoleStartupMessage.StartupBanner);
Console.Write(ConsoleStartupMessage.StartupMessage);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRequestDecompression();
builder.Services.AddFastEndpoints();


// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
 {
     options.UseSqlite(connectionString);
 }
 );


builder.Services.AddDataProtection();
builder.Services.AddAuthentication();

builder.Services.Configure<IdentityOptions>(options =>
{
   options.Password.RequireNonAlphanumeric = false;
   options.Password.RequireUppercase = false;
   options.Password.RequireLowercase = false;
   options.SignIn.RequireConfirmedAccount = false;
   options.SignIn.RequireConfirmedEmail = false;
});


builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
       .AddEntityFrameworkStores<ApplicationDbContext>()
           .AddSignInManager()
    .AddDefaultTokenProviders(); ;

builder.Services.AddTransient<PasswordHasher<ApplicationUser>>();
builder.Services.AddSingleton<GiraffeMetricServerState>();

builder.Services.AddHttpLogging();
builder.Services.AddScheduler();


var loggerConfig = new LoggerConfiguration();

loggerConfig.WriteTo.Console();
//todo: Enrcich all log events with class and method in order to reduce boilerplate
// why didnt i save all the doco locally. 


loggerConfig.Filter.ByExcluding(Matching.FromSource("Microsoft.EntityFrameworkCore.Database.Command"));

if (builder.Configuration.GetValue<bool>("LogToDisk"))
{
    loggerConfig.WriteTo.File("./logs/giraffemetric.log", rollOnFileSizeLimit: true, rollingInterval: RollingInterval.Day);
}

Log.Logger = loggerConfig.CreateLogger();

builder.Services.AddSerilog();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseRequestDecompression();

app.UseFastEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseHsts();
}
app.UseHttpLogging();
app.UseHttpsRedirection();


app.UseRouting();



using (var serviceScope = app.Services.CreateScope())
{
    // this will either create or migrate the db, depending on whether or not it exists. 
    var dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (dbContext.Database.GetPendingMigrations().Any())
    {
        dbContext.Database.Migrate();
    }

}

app.Services.UseScheduler(
    scheduler =>
    {

    });

app.Run();