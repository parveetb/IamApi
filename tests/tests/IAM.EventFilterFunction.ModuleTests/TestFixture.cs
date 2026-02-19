using Azure.Messaging.ServiceBus;
using IAM.EventFilterFunction.Configuration;
using IAM.EventFilterFunction.Functions;
using IAM.EventFilterFunction.Interfaces;
using IAM.EventFilterFunction.Services;
using IAM.EventFilterFunction.Settings;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using Moq;

namespace IAM.EventFilterFunction.ModuleTests
{
    public sealed class TestFixture
    {
        public Mock<GraphServiceClient> MockGraphServiceClient { get; set; } = new();
        public Mock<IRequestAdapter> MockRequestAdapter { get; set; } = new();
        public Mock<ISerializationWriterFactory> MockSerializationWriterFactory { get; set; } = new();
        public Mock<ServiceBusSender> MockServiceBusSender { get; set; } = new();
        public Mock<IAzureClientFactory<ServiceBusSender>> MockAzureClientFactory { get; set; } = new();
        public IConfiguration? Configuration { get; set; }
        public Mock<ILogger<Adb2cLoginIngestor>> MockLogger { get; set; } = new();
        public Mock<IDistributedCache> MockDistributedCache { get; set; } = new();
        public Mock<ILogger<CacheService>> MockCacheLogger { get; set; } = new();
        public Mock<ILogger<GraphService>> MockGraphServiceLogger { get; set; } = new();
        public TestFixture()
        {
            MockGraphServiceClient = new Mock<GraphServiceClient>(MockRequestAdapter.Object, string.Empty);
        }

        public IHost BuildHost(bool useMockCache = false)
        {

            MockSerializationWriterFactory.Setup(factory => factory.GetSerializationWriter(It.IsAny<string>())).Returns((string _) => new JsonSerializationWriter());
            MockRequestAdapter.SetupGet(adapter => adapter.SerializationWriterFactory).Returns(MockSerializationWriterFactory.Object);
            MockRequestAdapter.SetupGet(adapter => adapter.BaseUrl).Returns("http://graph.test.internal/mock");
            MockAzureClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(MockServiceBusSender.Object);

            MockLogger = new Mock<ILogger<Adb2cLoginIngestor>>();

            if (useMockCache)
            {
                MockDistributedCache = new Mock<IDistributedCache>();
            }

            var builder = FunctionsApplication.CreateBuilder([]);
            builder.Configuration.AddJsonFile("local.settings.json");
            Configuration = builder.Configuration;

            builder.Services.RegisterServices(builder.Configuration);

            builder.Services.AddAzureClients(configure =>
            {
                configure.AddClient<GraphServiceClient, GraphClientOptions>((_, _, provider) =>
                {
                    return MockGraphServiceClient.Object;
                });
            });

            builder.Services.Configure<EventFilteringSettings>(options => { options.MemberAppAppId = "MemberAppAppId"; options.MemberPortalAppId = "MemberAppAppId"; options.MyProductsAppId = "MemberAppAppId"; });

            //conditionally use mock or real cache
            if (useMockCache)
            {
                builder.Services.AddSingleton(MockDistributedCache.Object);
            }
            else
            {
                builder.Services.AddDistributedMemoryCache();
            }
            builder.Services.AddSingleton(MockAzureClientFactory.Object);

            builder.Services.AddSingleton<IAuditLogFilterService, AuditLogFilterService>();
            builder.Services.AddSingleton(MockLogger.Object);   //add mock logger
            builder.Services.AddSingleton(MockCacheLogger.Object);   //add cache mock logger
            builder.Services.AddSingleton(MockGraphServiceLogger.Object);   //add graph service logger
            builder.Services.AddSingleton<Adb2cLoginIngestor>();

            builder.Services.Configure<GraphSettings>(builder.Configuration.GetSection(GraphSettings.ConfigurationSection));

            return builder.Build();
        }

        public void MockGraphRequestResponse<T>(T? response, Method method) where T : IParsable
        {
            MockRequestAdapter.Setup(adapter => adapter.SendAsync(
                It.Is<RequestInformation>(info => info.HttpMethod == method),
                It.IsAny<ParsableFactory<T>>(),
                It.IsAny<Dictionary<string, ParsableFactory<IParsable>>?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response)
            .Verifiable();
        }

        //Mock Graph API exception
        public void MockGraphRequestException(Exception exception, Method method)
        {
            MockRequestAdapter.Setup(adapter => adapter.SendAsync(
                It.Is<RequestInformation>(info => info.HttpMethod == method),
                It.IsAny<ParsableFactory<IParsable>>(),
                It.IsAny<Dictionary<string, ParsableFactory<IParsable>>>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception)
            .Verifiable();
        }

        public void MockGraphRequestSuccess_withException<T>(T? response, Exception exception, Method method) where T : IParsable
        {
            MockRequestAdapter.SetupSequence(adapter => adapter.SendAsync(
                It.Is<RequestInformation>(info => info.HttpMethod == method),
                It.IsAny<ParsableFactory<T>>(),
                It.IsAny<Dictionary<string, ParsableFactory<IParsable>>?>(),
                It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception)
                .ReturnsAsync(response)
                .ReturnsAsync(response)
                .ReturnsAsync(response);
        }

    }
}
