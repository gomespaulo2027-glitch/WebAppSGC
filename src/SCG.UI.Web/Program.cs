using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using SCG.UI.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options => options.ServiceName = "WebAppSGC");

var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);

var app = builder.Build();
startup.Configure(app, app.Environment);
app.Run();

public partial class Program { }
