// HTTP POST endpoint to receive the JSON array
public static class TelemetryEndpoints 
{
    // This method will be called in Program.cs to set up the route
    public static void MapTelemetryRoutes(this WebApplication app)
    {
        // Define the POST endpoint for telemetry data
        // The endpoint expects a JSON array of TelemetryReading objects in the request body
        // The ChannelBuffer is injected to allow writing to the queue (queue is a singleton service)
        app.MapPost("/api/telemetry", async (TelemetryReading[] payload, ChannelBuffer queue) => 
        {
            // 1. Write the payload to the queue
            // 2. Return 200 OK instantly
        });
    }
}