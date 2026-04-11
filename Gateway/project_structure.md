🚀 rocket_telemetry.Gateway/
│
├── 📂 Api/ # The Ingestion Layer (The Producer)
│ └── 📄 TelemetryEndpoints.cs # HTTP POST endpoint to receive the JSON array
│
├── 📂 Core/ # The Domain Layer (The Contract)
│ ├── 📂 Models/
│ │ └── 📄 TelemetryReading.cs # The flat C# record representing our sensor data
│ └── 📂 Interfaces/
│ └── 📄 ITelemetryBuffer.cs # Interface defining our queue operations
│
├── 📂 Infrastructure/ # The Processing Layer (The Buffer & Consumer)
│ ├── 📂 Messaging/
│ │ └── 📄 ChannelBuffer.cs # The Singleton wrapper holding our BoundedChannel
│ └── 📂 Workers/
│ └── 📄 IngestionWorker.cs # The BackgroundService that reads from the channel
│
├── 📂 Persistence/ # The Cold Path (Empty for now)
│ └── 📄 TelemetryRepository.cs # Where our raw Dapper SQL inserts will eventually live
│
├── 📂 Broadcast/ # The Hot Path (Empty for now)
│ └── 📄 MissionControlHub.cs # Where our SignalR WebSocket hub will eventually live
│
├── 📄 appsettings.json # Configuration (queue sizes, future DB strings)
└── 📄 Program.cs # The entry point and Dependency Injection container
