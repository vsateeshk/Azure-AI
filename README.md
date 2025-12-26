# Azure-AI Console Application

A comprehensive C# console application powered by **Microsoft Semantic Kernel** that demonstrates advanced AI integration with Azure services and Model Context Protocol (MCP) support.

---

## 📋 Project Overview

This is an interactive AI agent built with the Semantic Kernel framework, enabling intelligent function calling, chat completions, and integration with external tools and APIs.

---

## 🎯 Key Features

### 1. **Azure AI Inference Integration**

- Utilizes **GitHub AI Models** with Azure AI Inference connector
- Supports advanced language models (OpenAI GPT-4.1)
- Configuration-driven endpoint management
- Seamless chat completion capabilities

### 2. **Custom Kernel Plugins** (Semantic Kernel Functions)

#### **DateTime Plugin**

- Function: `get_current_date_time`
- Returns current date and time in full format
- Useful for time-aware conversations

#### **Personal Information Plugins**

- **Ranvitha Vinjamuri Plugin**: Provides information about Ranvitha Vinjamuri (YouTuber)
- **Kailashya Vinjamuri Plugin**: Provides information about Kailashya Vinjamuri

#### **Weather Forecast Plugin** (Available but Disabled)

- Retrieves weather forecast data using National Weather Service API
- Takes latitude and longitude as parameters
- Returns forecast zone URL and detailed weather information
- Demonstrates external API integration within Semantic Kernel

### 3. **Model Context Protocol (MCP) Support**

- **FileSystem MCP Server Integration**: Connects to `@modelcontextprotocol/server-filesystem`
- Enables the AI to interact with the file system in a controlled manner
- Configured to access the `Data/` folder
- Adds filesystem tools as kernel plugins dynamically

### 4. **Intelligent Function Calling**

- **Auto Function Choice Behavior**: AI automatically selects and invokes appropriate plugins based on context
- **Concurrent Function Invocation**: Supports parallel execution of multiple functions
- **Configurable Settings**: Temperature, token limits, and function behavior options

### 5. **Chat History Management**

- **Context Truncation**: Reduces chat history to maintain manageable context
- **System Message**: Initializes chat with a helpful AI assistant persona
- **Persistent Conversation**: Maintains chat history across multiple interactions

### 6. **Configuration Management**

- Uses **appsettings.json** for secure configuration
- Supports **User Secrets** for sensitive API keys
- Environment variable support
- Configuration builder pattern with multiple sources

---

## 🛠️ Technology Stack

| Component                          | Version         | Purpose                  |
| ---------------------------------- | --------------- | ------------------------ |
| .NET                               | 9.0             | Framework                |
| Microsoft.SemanticKernel           | 1.67.1          | Core AI orchestration    |
| Azure AI Inference                 | 1.68.0-beta     | Azure model integration  |
| ModelContextProtocol               | 0.5.0-preview.1 | Tool/resource protocol   |
| Microsoft.Extensions.Configuration | 10.0.0          | Configuration management |

---

## 🚀 Getting Started

### Prerequisites

- .NET 9.0 SDK
- Node.js (for MCP FileSystem server)
- GitHub AI Models access token
- User Secrets configured with API credentials

### Configuration

1. **Set up User Secrets** (for sensitive data):

```bash
dotnet user-secrets init
dotnet user-secrets set "apikey" "your-github-pat-token"
```

2. **Update appsettings.json**:

```json
{
  "modelid": "openai/gpt-4.1",
  "endpoint": "https://models.github.ai/inference",
  "apikey": "your-api-key-here"
}
```

3. **Ensure Data folder exists**:

```
Data/
└── (Your data files here)
```

### Running the Application

```bash
dotnet run
```

The application will start an interactive console where you can:

- Ask questions about datetime, people, or weather
- Have multi-turn conversations
- Leverage AI-powered function calling
- Access filesystem operations via MCP

---

## 💬 Usage Examples

```
Enter your prompt: What is the current date and time?
[AI responds with current datetime using GetCurrentDateTime plugin]

Enter your prompt: Tell me about Ranvitha Vinjamuri
[AI responds using GetDataAboutRanvitha plugin]

Enter your prompt: What files are in my Data folder?
[AI accesses filesystem via MCP FileSystem server]
```

---

## 🔌 Architecture

### Plugin System

```
Kernel
├── GetDateTimePlugin (KernelFunction: get_current_date_time)
├── GetDataAboutRanvitha (KernelFunction: about_ranvitha_vinjamuri)
├── GetDataAboutKailashya (KernelFunction: about_Kailashya_vinjamuri)
└── FileSystem MCP Tools (Dynamic)
    └── Filesystem operations from @modelcontextprotocol/server-filesystem
```

### Execution Flow

1. User enters a prompt
2. Prompt added to chat history with system message
3. AI model evaluates available functions
4. Auto function calling invokes relevant plugins
5. Results aggregated and returned to user
6. Response added to history
7. Chat history truncated if necessary

---

## ⚙️ Configuration Details

### AzureAIInferencePromptExecutionSettings

- **Temperature**: 0.9 (Creative responses)
- **MaxTokens**: 1500 (Response length limit)
- **FunctionChoiceBehavior**: Auto with concurrent invocation

### Chat History Truncation

- **Target Count**: 10 messages
- Maintains manageable context window
- Reduces token usage for long conversations

---

## 📝 Project Structure

```
Azure-AI/
├── Program.cs (Main application logic)
├── SK_Console.csproj (Project configuration)
├── appsettings.json (Configuration file)
├── Data/ (Data folder for MCP FileSystem)
├── README.md (This file)
└── weather.http (HTTP client test file)
```

---

## 🔐 Security Considerations

- API keys stored in **User Secrets**, not in source code
- Support for environment variable overrides
- Configuration hierarchy: appsettings.json → Environment Variables → User Secrets
- FileSystem MCP access restricted to designated `Data/` folder

---

## 📚 Future Enhancements

- [ ] Enable Weather Forecast Plugin for production use
- [ ] Add additional custom plugins
- [ ] Implement streaming responses
- [ ] Add conversation logging and persistence
- [ ] Create REST API wrapper
- [ ] Add multi-language support
- [ ] Implement conversation analytics

---

## 📄 License

This project is part of the Semantic Kernel

---

## 👤 Author Information

[Sateesh Kumar Vinjamuri](https://www.linkedin.com/in/sateeshvinjamuri/)

- **Project**: Azure AI Console with Semantic Kernel
- **Module**: - Azure AI Integration
- **Course**: Semantic Kernel Development

---

## 🤝 Contributing

This is an educational project. Feel free to extend with additional plugins and features.

---

## 📞 Support

For issues or questions, refer to:

- [Microsoft Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Model Context Protocol](https://modelcontextprotocol.io/)
- [GitHub AI Models](https://github.com/models)
