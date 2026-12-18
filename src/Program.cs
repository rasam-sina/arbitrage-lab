using ArbitrageLab;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 32_768);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/quote", (Request input) =>
{
    try { return Results.Ok(OrderBook.Match(input)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.Run();
