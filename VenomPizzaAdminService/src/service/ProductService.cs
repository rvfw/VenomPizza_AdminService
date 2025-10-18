using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using VenomPizzaAdminService.kafka;
using VenomPizzaAdminService.models;

namespace VenomPizzaAdminService.services;

public class ProductService:IProductService
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<ProductService> _logger;
    private readonly KafkaSettings _kafkaSettings;
    
    public ProductService(IProducer<string, string> producer,ILogger<ProductService> logger, IOptions<KafkaSettings> kafkaSettings)
    {
        _producer = producer;
        _logger = logger;
        _kafkaSettings = kafkaSettings.Value;
    }
    public async Task AddProduct(ProductDto productDto)
    {
        productDto.Validate();
        await SendInProductUpdatedTopic("product_added", productDto.Id, productDto);
    }

    public async Task UpdateProduct(ProductDto productDto)
    {
        productDto.Validate();
        await SendInProductUpdatedTopic("product_updated", productDto.Id, productDto);
    }

    public async Task DeleteProduct(int id)
    {
        if(id<0)
            throw new ArgumentException("Id {id} не может быть меньше 0");
        await SendInProductUpdatedTopic("product_deleted", id);
    }
    
    private async Task SendInProductUpdatedTopic(string eventType, int id, ProductDto? productDto=null)
    {
        var message = new KafkaEvent<ProductDto?>(eventType, productDto){Id=id};
        var kafkaMessage = new Message<string, string>
        {
            Key = id.ToString(),
            Value = JsonSerializer.Serialize(message)
        };
        await _producer.ProduceAsync(_kafkaSettings.Topics.ManageProduct, kafkaMessage);
        _logger.LogInformation($"Отправлено {kafkaMessage.Value} в {_kafkaSettings.Topics.ManageProduct}");
    }
}