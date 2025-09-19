# Realtime Monitoring Application

This project is a real-time monitoring application that displays CPU and RAM usage percentages. It utilizes various technologies including .NET for the backend, Python for the agent, and a React-based frontend. The application communicates through MQTT and WebSocket protocols, and it uses Redis for data storage. All components are containerized using Docker.

## Project Structure

```
realtime-monitoring-app
├── agent                # Python agent for collecting metrics
│   └── cpu_ram_agent.py
├── backend              # .NET backend application
│   ├── src
│   │   ├── Program.cs
│   │   ├── Controllers
│   │   │   └── MetricsController.cs
│   │   ├── Services
│   │   │   └── MqttService.cs
│   │   └── WebSocket
│   │       └── MetricsWebSocketHandler.cs
│   ├── Dockerfile
│   └── appsettings.json
├── broker               # MQTT broker configuration
│   └── docker-compose-mqtt.yml
├── redis                # Redis configuration
│   └── docker-compose-redis.yml
├── frontend             # Frontend application
│   ├── src
│   │   ├── App.js
│   │   ├── components
│   │   │   └── MetricsDisplay.js
│   │   └── services
│   │       └── api.js
│   ├── package.json
│   └── Dockerfile
├── docker-compose.yml    # Orchestrates all services
└── README.md            # Project documentation
```

## Technologies Used

- **Backend**: .NET
- **Agent**: Python
- **Frontend**: React
- **Data Storage**: Redis
- **Communication**: MQTT, WebSocket
- **Containerization**: Docker

## Setup Instructions

1. **Clone the repository**:
   ```
   git clone <repository-url>
   cd realtime-monitoring-app
   ```

2. **Build and run the services**:
   Use Docker Compose to build and run all services:
   ```
   docker-compose up --build
   ```

3. **Access the application**:
   Open your web browser and navigate to `http://localhost:3000` to view the frontend interface displaying real-time CPU and RAM usage.

## Usage

- The Python agent collects CPU and RAM metrics and publishes them to the MQTT broker.
- The .NET backend subscribes to the MQTT broker for incoming metrics and provides a REST API for the frontend to fetch the latest data.
- The frontend displays the metrics in real-time using WebSocket connections.

## Contributing

Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License

This project is licensed under the MIT License.