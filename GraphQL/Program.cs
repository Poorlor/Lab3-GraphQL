using KeyNotFoundException = System.Collections.Generic.KeyNotFoundException;
using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Data;
using GraphQL.DataAccess.Entity;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
if (string.IsNullOrEmpty(builder.Configuration["urls"]))
    builder.WebHost.UseUrls("http://localhost:5070");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions()
    .AddErrorFilter(error => error.Exception switch
    {
        ArgumentException ex => error.WithMessage(ex.Message).WithCode("INVALID_INPUT"),
        KeyNotFoundException ex => error.WithMessage(ex.Message).WithCode("NOT_FOUND"),
        DbUpdateException => error.WithMessage("Данные изменились. Проверьте запись.").WithCode("CONFLICT"),
        _ => error
    });
builder.Services.AddScoped<MovieRepository>();
builder.Services.AddScoped<HallRepository>();
builder.Services.AddScoped<ScreeningRepository>();
builder.Services.AddScoped<TicketRepository>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DataSeeder.SeedData(db);
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseWebSockets();
app.MapControllerRoute("cinema", "Cinema/{action=Index}", new { controller = "Cinema" });
app.MapGraphQLHttp("/api/graphql").WithOptions(new GraphQLHttpOptions
{
    EnableGetRequests = true
});
app.MapGraphQL("/graphql").WithOptions(new GraphQLServerOptions
{
    Tool = { ServeMode = GraphQLToolServeMode.Embedded }
});
app.MapFallbackToController("Index", "Cinema");
app.Run();
