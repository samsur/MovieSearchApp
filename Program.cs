using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MovieSearchApp;
using MovieSearchApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for external API calls
builder.Services.AddScoped(sp => new HttpClient());
builder.Services.AddScoped<IMovieService, MovieService>();

await builder.Build().RunAsync();
