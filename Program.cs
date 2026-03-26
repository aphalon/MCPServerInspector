using ModelContextProtocol.Client;

namespace MCPServerInspector
{
    internal class Program
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        static async Task Main(string[] args)
        {
            
            string endpoint = args[0];

            if (string.IsNullOrEmpty(endpoint))
            {
                Console.WriteLine("Please provide the MCP server endpoint as a command-line argument.");
                return;
            }

            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var endpointUri))
            {
                Console.WriteLine("Invalid endpoint URL. Please provide a valid URL as a command-line argument.");
                return;
            }
            else
            {
                endpoint = $"{endpointUri.Scheme}://{endpointUri.Host}:{endpointUri.Port}/mcp";
            }

            // 1. Setup the HTTP Transport using the new v1.1.0 unified class
            var transportOptions = new HttpClientTransportOptions
            {
                // Make sure this matches the port your ASP.NET Core server is running on

                Endpoint = new Uri(endpoint)
            };

            // The SDK handles the underlying HttpClient and SSE streaming automatically
            var transport = new HttpClientTransport(transportOptions);

            // 2. Create and start the client using the new static factory method
            // This automatically handles the connection handshake
            await using var client = await McpClient.CreateAsync(transport);

            Console.WriteLine("Connected to MCP Server!");

            // 3. Ask the server for its capabilities
            var tools = await client.ListToolsAsync();

            Console.WriteLine($"\nFound {tools.Count} tools exposed by the server:\n");

            foreach (var tool in tools)
            {
                Console.WriteLine($" - Name: {tool.Name}");
                Console.WriteLine($" - Desc: {tool.Description}");

                // The InputSchema is the JSON representation of the parameters the LLM needs
                Console.WriteLine($" - Schema: {tool.JsonSchema}");
                Console.WriteLine("-------------------------------------------------");
            }

            // 4. (Optional) How to actually execute your C# tool from this client
            /*
            try 
            {
                var arguments = new Dictionary<string, object?>
                {
                    { "key", "test-key-123" }
                };

                var result = await client.CallToolAsync("search_some_data", arguments);

                // Results come back as a list of content blocks (usually Text)
                var textContent = result.Content.FirstOrDefault(c => c.Type == "text")?.Text;
                Console.WriteLine($"Result: {textContent}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Tool execution failed: {ex.Message}");
            }
            */
        }
    }
}