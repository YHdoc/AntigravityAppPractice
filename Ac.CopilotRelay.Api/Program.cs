using System.Net.Http.Headers;
using Ac.CopilotRelay.Api.Services;
using Ac.CopilotRelay.Api.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<DirectLineOptions>(builder.Configuration.GetSection("DirectLine"));

builder.Services.AddHealthChecks();

builder.Services.AddHttpClient<IDirectLineClient, DirectLineClient>((sp, http) =>
{
    var options = sp.GetRequiredService<IOptions<DirectLineOptions>>().Value;
    http.BaseAddress = new Uri(options.Endpoint ?? "https://directline.botframework.com");
    http.Timeout = TimeSpan.FromSeconds(15);
    http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();


