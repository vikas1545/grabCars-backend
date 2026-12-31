using Meilisearch;
using SearchService.Data;
using SearchService.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

//add MeilisearchClient as singleton service so that same instance of it can be used throughout the application
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new MeilisearchClient(config["MeiliSearch:Url"], config["MeiliSearch:ApiKey"]);
});

builder.Services.AddSwaggerGen();
var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/api/search", SearchEndpoints.GetSearchResults);


try
{
    await DbInitializer.InitDb(app);
}
catch (Exception e)
{
    Console.WriteLine($"Failed to seed search: {e.Message}");
}

app.Run();


