using System;
using System.Text;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using Microsoft.Extensions.Logging;

namespace RealtimeMonitoringApp.Services
{
    public class MqttService
    {
        private readonly IMqttClient _mqttClient;
        private readonly ILogger<MqttService> _logger;
        private readonly string _brokerAddress = "mqtt://localhost"; // Update with your broker address
        private readonly string _topic = "metrics/cpu_ram";

        public MqttService(ILogger<MqttService> logger)
        {
            _logger = logger;
            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();
        }

        public async Task ConnectAsync()
        {
            var options = new MqttClientOptionsBuilder()
                .WithClientId("BackendClient")
                .WithTcpServer(_brokerAddress)
                .Build();

            try
            {
                await _mqttClient.ConnectAsync(options);
                _logger.LogInformation("Connected to MQTT broker.");
                await SubscribeToMetricsTopic();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not connect to MQTT broker.");
            }
        }

        private async Task SubscribeToMetricsTopic()
        {
            await _mqttClient.SubscribeAsync(new MqttTopicFilterBuilder()
                .WithTopic(_topic)
                .Build());

            _mqttClient.UseApplicationMessageReceivedHandler(e =>
            {
                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                _logger.LogInformation($"Received message: {payload} from topic: {e.ApplicationMessage.Topic}");
                // Handle the received message (e.g., store in Redis)
            });

            _logger.LogInformation($"Subscribed to topic: {_topic}");
        }

        public async Task PublishMetricsAsync(string message)
        {
            var mqttMessage = new MqttApplicationMessageBuilder()
                .WithTopic(_topic)
                .WithPayload(message)
                .WithExactlyOnceQoS()
                .WithRetainFlag()
                .Build();

            await _mqttClient.PublishAsync(mqttMessage);
            _logger.LogInformation($"Published message: {message} to topic: {_topic}");
        }

        public async Task DisconnectAsync()
        {
            await _mqttClient.DisconnectAsync();
            _logger.LogInformation("Disconnected from MQTT broker.");
        }
    }
}