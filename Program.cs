var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
var app = builder.Build();

app.UseDeveloperExceptionPage();
//allows us to serve index.html as default webpage
app.UseDefaultFiles();
//allows us to server files from wwwroot
app.UseStaticFiles();

app.MapRazorPages();
//app.MapGet("/", () => "Hello World!");

// app.Run(async ctx =>
// {
//     await ctx.Response.WriteAsync("<html><body><h1>Welcome to FreeBilling</h1></body></html>");
// });

app.Run();
