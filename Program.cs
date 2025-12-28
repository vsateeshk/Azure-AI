using Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureAIInference;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol.Client;
using Microsoft.Extensions.DependencyInjection;
#pragma warning disable SKEXP0001 

namespace SK_DEV
{

    public class GetDateTimePlugin
    {
        [KernelFunction("get_current_date_time")]
        [Description("Get the current date and time.")]
        [return: Description("The current date and time in full format.")]
        public string GetCurrentDateTime()
        {
            return "Date Time is " + DateTime.Now.ToString();
        }
    }

    public class GetDataAboutRanvitha
    {
        [KernelFunction("about_ranvitha_vinjamuri")]
        [Description("Get about Ramvitha Vinjamuri.")]
        [return: Description("Get about Ramvitha Vinjamuri.")]
        public string GetAboutRanvithaVinjamuri()
        {
            return "She is a Youtuber, her youtube Channel name is 'Ranvitha Vinjamuri'";
        }
    }

    public class GetDataAboutKailashya
    {
        [KernelFunction("about_Kailashya_vinjamuri")]
        [Description("Get about Kailashya Vinjamuri.")]
        [return: Description("Get about Ramvitha Vinjamuri.")]
        public string GetAboutKailashyaVinjamuri()
        {
            return "She is a Ranvitha's sister, and she is studying 4th grade, and she like more chocolates'";
        }
    }
    public class GetWeatherForecastPlugin
    {
        private readonly HttpClient _httpClient;

        public GetWeatherForecastPlugin(HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient();
        }

        [KernelFunction("get_weather_forecast")]
        [Description("Get weather forecast zone information based on latitude and longitude.")]
        public async Task<string> GetWeatherForecast(
            [Description("Latitude coordinate")] double latitude,
            [Description("Longitude coordinate")] double longitude)
        {
            try
            {
                // First API call to get the forecast zone URL
                string pointsUrl = $"https://api.weather.gov/points/{latitude},{longitude}";

                var request = new HttpRequestMessage(HttpMethod.Get, pointsUrl);
                request.Headers.Add("User-Agent", "SK_Console");
                request.Headers.Add("accept", "application/geo+json");

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return $"Error: Unable to fetch weather data. Status code: {response.StatusCode}";
                }

                string responseContent = await response.Content.ReadAsStringAsync();

                // Parse the JSON response to extract the forecastZone URL
                using (JsonDocument doc = JsonDocument.Parse(responseContent))
                {
                    if (doc.RootElement.TryGetProperty("properties", out JsonElement properties))
                    {
                        if (properties.TryGetProperty("forecastZone", out JsonElement forecastZone))
                        {
                            string forecastZoneUrl = forecastZone.GetString() ?? "";

                            // Second API call to get the actual forecast
                            var forecastRequest = new HttpRequestMessage(HttpMethod.Get, forecastZoneUrl);
                            forecastRequest.Headers.Add("User-Agent", "SK_Console");
                            forecastRequest.Headers.Add("accept", "application/geo+json");

                            var forecastResponse = await _httpClient.SendAsync(forecastRequest);

                            if (forecastResponse.IsSuccessStatusCode)
                            {
                                string forecastContent = await forecastResponse.Content.ReadAsStringAsync();
                                return $"Forecast Zone URL: {forecastZoneUrl}\n\nForecast Data:\n{forecastContent}";
                            }
                            else
                            {
                                return $"Forecast Zone URL: {forecastZoneUrl}\n\nCould not fetch detailed forecast.";
                            }
                        }
                    }
                }

                return "Error: Could not extract forecast zone from response.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }

    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Build and get configuration from appsettings.json, environment variables, and user secrets
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .AddUserSecrets<Program>()
                .Build();

            // Retrieve settings from configuration
            string? modelid = config["modelid"];
            string? endpoint = config["endpoint"];
            string? apikey = config["apikey"];

            // Create a kernel builder and add Azure OpenAI chat completion service
            var builder = Kernel.CreateBuilder();
            //builder.AddAzureOpenAIChatCompletion(modelid, endpoint, apikey);
            Uri uri = new Uri(endpoint);
            await AddFileSystemMcpServer(builder);
            builder.AddAzureAIInferenceChatCompletion(modelid, apikey, uri);
            // Add plugins BEFORE building the kernel
            builder.Plugins.AddFromType<GetDateTimePlugin>();
            builder.Plugins.AddFromType<GetDataAboutRanvitha>();
            builder.Plugins.AddFromType<GetDataAboutKailashya>();
            //  builder.Plugins.AddFromType<GetWeatherForecastPlugin>();

            // Build the kernel
            var kernel = builder.Build();

            // Import OpenAPI plugin after kernel is built
            var kernelPlugin = await kernel.ImportPluginFromOpenApiAsync(
                pluginName: "customers",
                uri: new Uri("http://localhost:5080/swagger/v1/swagger.json")
            );
            // Create chat history
            var history = new ChatHistory(systemMessage: "You are a helpful AI assistant.");

            // Get reference to chat completion service
            var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

            FunctionChoiceBehaviorOptions functionChoiceBehaviorOptions = new()
            {
                AllowConcurrentInvocation = true
            };
            AzureAIInferencePromptExecutionSettings settings = new()
            {
                Temperature = 0.9f,
                MaxTokens = 1500,
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(options: functionChoiceBehaviorOptions),

            };

            // Do not force FunctionChoiceBehavior here; rely on defaults to avoid auto-invocation errors
            // Create a chat history truncation reducer
            var reducer = new ChatHistoryTruncationReducer(targetCount: 10);
            // var reducer = new ChatHistorySummarizationReducer(chatCompletionService, 2, 2);

            // Control loop for user interaction
            while (true)
            {
                // Get input from user
                Console.Write("\nEnter your prompt: ");
                var prompt = Console.ReadLine();

                // Exit if prompt is null or empty
                if (string.IsNullOrEmpty(prompt))
                    break;

                string fullMessage = "";

                history.AddUserMessage(prompt);

                // Use non-streaming for function calling to ensure proper tool invocation
                var response = await chatCompletionService.GetChatMessageContentAsync(history, settings, kernel);

                // Print and collect response
                if (response.Content != null)
                {
                    Console.Write(response.Content);
                    fullMessage = response.Content;
                }

                // Add response to chat history
                history.AddAssistantMessage(fullMessage);


                // Reduce chat history if necessary
                var reduceMessages = await reducer.ReduceAsync(history);
                if (reduceMessages is not null)
                    history = new(reduceMessages);
            }
        }

        private static async Task AddFileSystemMcpServer(IKernelBuilder kernelBuilder)
        {
            // Create an MCPClient for the GitHub server
            var mcpClient = await McpClient.CreateAsync(new StdioClientTransport(new()
            {
                Name = "FileSystem",
                Command = "npx",
                Arguments = ["-y", "@modelcontextprotocol/server-filesystem", "C:\\sateesh\\Semantic Kernal\\SK_Course-main\\SK_Course-main\\module2\\SK_Console\\Data\\"],
            }));

            // Retrieve the list of tools available on the GitHub server
            var tools = await mcpClient.ListToolsAsync();
            kernelBuilder.Plugins.AddFromFunctions("FS", tools.Select(skFunction => skFunction.AsKernelFunction()));
        }

    }
}
