using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using VenomPizzaAdminService.kafka;
using VenomPizzaAdminService.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IProductService,ProductService>();
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton(provider =>
{
    var config = new ProducerConfig { BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] };
    return new ProducerBuilder<string,string>(config).Build();
});
builder.Services.AddSingleton(provider =>
{
    var kafkaSettings = provider.GetRequiredService<IOptions<KafkaSettings>>().Value;
    var config = new ConsumerConfig
    {
        BootstrapServers = kafkaSettings.BootstrapServers,
        GroupId = kafkaSettings.GroupId,
        AutoOffsetReset = AutoOffsetReset.Earliest,
        EnableAutoCommit = false,
    };
    return new ConsumerBuilder<string,string>(config).Build();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "MyCorsPolicy",
        policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});
builder.Logging.AddConsole();
builder.Logging.AddDebug();





var app = builder.Build();

app.UseRouting();
app.MapStaticAssets();
app.UseCors("MyCorsPolicy");
app.MapControllers();

app.Run();