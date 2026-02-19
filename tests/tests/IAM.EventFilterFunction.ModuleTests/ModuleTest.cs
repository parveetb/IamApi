using Azure.Messaging.EventHubs;
using Azure.Messaging.ServiceBus;
using IAM.EventFilterFunction.Constants;
using IAM.EventFilterFunction.Functions;
using IAM.EventFilterFunction.Models.Adb2c;
using IAM.EventFilterFunction.Models.Dtos;
using IAM.EventFilterFunction.Models.Enums;
using IAM.EventFilterFunction.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Moq;
using System.Text;
using System.Text.Json;
namespace IAM.EventFilterFunction.ModuleTests;

[TestClass]
public class ModuleTest
{
    [TestMethod]
    public async Task AuditLogFilter_ExecutedSuccessfully_ServiceBusIsInvoked()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData();
        testFixture.MockGraphRequestResponse(user, Method.GET);

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Once, "ServiceBus method should have been called");
    }

    [TestMethod]
    public async Task AuditLogFilter_ExecutedSuccessfully_ServiceBusIsInvoked_ContentVerified()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        string userGuid = Guid.NewGuid().ToString();
        var eventData = ArrangeEventData(numberOfEvents: 1, userGuid: userGuid);
        testFixture.MockGraphRequestResponse(user, Method.GET);

        ServiceBusMessage? capturedMessage = null;
        testFixture.MockServiceBusSender.Setup(s => s.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()))
            .Callback<ServiceBusMessage, CancellationToken>((message, token) =>
            {
                capturedMessage = message;
            })
            .Returns(Task.CompletedTask);


        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Once, "ServiceBus method should have been called");

        // Verify the ServiceBus content
        Assert.IsNotNull(capturedMessage);
        Assert.AreEqual("Login", capturedMessage.Subject);
        Assert.IsTrue(capturedMessage.MessageId.Contains("123-myproducts-web"));
        var message = JsonSerializer.Deserialize<SuccessfulLoginEvent>(Encoding.UTF8.GetString(capturedMessage.Body));
        Assert.AreEqual(message.Id, userGuid);
        Assert.AreEqual(message.CustomerNumber, 123);
        Assert.AreEqual(message.Source, "MyProducts");
        Assert.AreEqual(message.Platform, PlatformType.Web);   

    }

    [TestMethod]
    public async Task AuditLogFilter_FourEventsProcessedExecutedSuccessfully_ServiceBusIsInvoked()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData(numberOfEvents: 4);
        testFixture.MockGraphRequestResponse(user, Method.GET);

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Exactly(4), "ServiceBus method should have been called four times");
    }

    [TestMethod]
    public async Task AuditLogFilter_ServiceBusSenderFails_ShouldThrowsException()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData();
        testFixture.MockGraphRequestResponse(user, Method.GET);
        var expectedException = new ServiceBusException("Service Bus connection Failed", ServiceBusFailureReason.ServiceCommunicationProblem);
        testFixture.MockServiceBusSender.Setup(s => s.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>())).ThrowsAsync(expectedException);  // setup the serviceBusSender mock to throw

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify logger was called with Warning Level and the message
        testFixture.MockLogger.Verify(
           x => x.Log(
               LogLevel.Warning, It.IsAny<EventId>(), It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to process login event")),
               It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.AtLeastOnce, "Error should have been logged");

        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Once, "ServiceBus method should have been called");
    }

    [TestMethod]
    public async Task AuditLogFilter_FourEventsSent_ServiceBusSenderFails_ShouldThrowsExceptionFourTimes()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData(numberOfEvents: 4);
        testFixture.MockGraphRequestResponse(user, Method.GET);
        var expectedException = new ServiceBusException("Service Bus connection Failed", ServiceBusFailureReason.ServiceCommunicationProblem);
        testFixture.MockServiceBusSender.Setup(s => s.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>())).ThrowsAsync(expectedException);  // setup the serviceBusSender mock to throw

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify logger was called with Warning Level and the message
        testFixture.MockLogger.Verify(
           x => x.Log(
               LogLevel.Warning, It.IsAny<EventId>(), It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to process login event")),
               It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Exactly(4), "Error should have been logged 4 times");

        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Exactly(4), "ServiceBus method should have been called 4 times");
    }

    [TestMethod]
    public async Task AuditLogFilter_FourEventsSent_ServiceBusSenderFailsOnce_ShouldThrowsExceptionOnce()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData(numberOfEvents: 4);
        testFixture.MockGraphRequestResponse(user, Method.GET);
        var expectedException = new ServiceBusException("Service Bus connection Failed", ServiceBusFailureReason.ServiceCommunicationProblem);
        testFixture.MockServiceBusSender.SetupSequence(s => s.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>())) // setup the serviceBusSender mock to throw exception once and be successful three times.
            .ThrowsAsync(expectedException)
            .Returns(Task.CompletedTask)
            .Returns(Task.CompletedTask)
            .Returns(Task.CompletedTask);
        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify logger was called with Warning Level and the message
        testFixture.MockLogger.Verify(
           x => x.Log(
               LogLevel.Warning, It.IsAny<EventId>(), It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to process login event")),
               It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Exactly(1), "Error should have been logged only 1 time");

        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Exactly(4), "ServiceBus method should have been called 4 times");
    }

    [TestMethod]
    public async Task AuditLogFilter_WhenDistributedCacheFails_ShouldLogErrorAndContinue()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost(useMockCache: true);  //uses mock cache
        var user = ArrangeUser();
        var eventData = ArrangeEventData();
        testFixture.MockGraphRequestResponse(user, Method.GET);
        var expectedException = new InvalidOperationException("Cache unavailable");
        testFixture.MockDistributedCache.Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(expectedException); //setup cache to throw exception

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        testFixture.MockDistributedCache.Verify(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.AtLeastOnce);
        // Verify cache logger was called with Error Level and the message
        testFixture.MockCacheLogger.Verify(x => x.Log(LogLevel.Error, It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to retrieve value from cache")), It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.AtLeastOnce, "Error should have been logged");

        // Verify the ServiceBus method is called
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Once, "ServiceBus method should have been called");
    }

    [TestMethod]
    public async Task AuditLogFilter_WhenGraphAPIFails_ShouldLogError()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData();
        testFixture.MockGraphRequestException(new Microsoft.Graph.ServiceException("Graph API unavailable"), Method.GET); // setup GraphAPI to throw exception

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify logger was called with Error Level and the message
        testFixture.MockGraphServiceLogger.Verify(
           x => x.Log(
            LogLevel.Error, It.IsAny<EventId>(), It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Graph user")),
            It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.AtLeastOnce, "Error should have been logged");

    }

    [TestMethod]
    public async Task AuditLogFilter_FourEventsSent_WhenGraphAPIFailsOnce_ShouldLogError()
    {
        // Arrange
        var testFixture = new TestFixture();
        var host = testFixture.BuildHost();
        var user = ArrangeUser();
        var eventData = ArrangeEventData(numberOfEvents: 4);
        testFixture.MockGraphRequestSuccess_withException(user, new Microsoft.Graph.ServiceException("Graph API unavailable"), Method.GET); // setup GraphAPI to throw an exception and then three successful run

        // Act
        var function = host.Services.GetRequiredService<Adb2cLoginIngestor>();
        await function.RunAsync(eventData);

        // Assert
        // Verify logger was called with Error Level and the message
        testFixture.MockGraphServiceLogger.Verify(
           x => x.Log(
            LogLevel.Error, It.IsAny<EventId>(), It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to retrieve customer number from graph for user")),
            It.IsAny<Exception>(), It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Exactly(1), "Error should have been logged once");

        // Verify the ServiceBus method is called 3 times 
        testFixture.MockServiceBusSender.Verify(s => s.SendMessageAsync(
            It.Is<ServiceBusMessage>(m => m.Subject == "Login"),
            It.IsAny<CancellationToken>()), Times.Exactly(3), "ServiceBus method should have been called 3 times");

    }

    private User ArrangeUser()
    {
        var customerNumber = "123";
        var additionalData = new Dictionary<string, object>();
        var graphCustomerNumberProperty = "extension__customerNumber";
        additionalData.Add(graphCustomerNumberProperty, customerNumber);
        var user = new User
        {
            AdditionalData = additionalData,
        };
        return user;
    }
    private EventData[] ArrangeEventData(int numberOfEvents = 1, string? userGuid = null)
    {
        var eventDataList = new List<EventData>(numberOfEvents);

        AuditLogEvent auditLog;

        int i = 0;
        while (i < numberOfEvents)
        {
            var userId = !String.IsNullOrEmpty(userGuid) ? userGuid : Guid.NewGuid().ToString();
            var cacheKey = $"{GraphService.CustomerNumberCachePrefix}{userId}";
            auditLog = new AuditLogEvent
            {
                Records = new()
            {
               new() {
                   Properties = new()
                   {
                        Id= userId,
                       Category= AuditLogConstants.AuthenticationCategory,
                       ActivityDisplayName= AuditLogConstants.IssueTokenActivityName,
                       Result= AuditLogConstants.SuccessResult,
                       ResultReason= "",
                       ActivityDateTime= DateTime.Now,
                       AdditionalDetails = new(){
                           new(){ Key = "ApplicationId", Value = "MemberAppAppId" },
                           new(){ Key = "GrantType", Value = "authorization_code" },
                       },
                   }
               }
            }
            };
            var payload = JsonSerializer.SerializeToUtf8Bytes(auditLog);
            eventDataList.Add(new EventData(JsonSerializer.SerializeToUtf8Bytes(auditLog)));
            i++;
        }

        var eventData = eventDataList.ToArray();
        return eventData;
    }
}
