using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

var endpoint = "https://polza.ai/api/v1";
var model = "qwen/qwen3.5-9b";
var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

var chatClient = new OpenAIClient(
  new ApiKeyCredential(apiKey),
  new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
)
  .GetChatClient(model)
  .AsIChatClient();

builder.Services.AddSingleton(chatClient);

var instructions = """
Вы специалист технической поддержки первой линии.
Отвечайте кратко, профессионально и строго по диагностике сети и VPN
""";

builder.Services.AddSingleton<AIAgent>(sp =>
  sp.GetRequiredService<IChatClient>()
    .AsAIAgent(name: "NetworkSupport", instructions: instructions)
);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost(
  "/api/chat",
  async (ChatRequest request, AIAgent nsa) =>
  {
      var response = await nsa.RunAsync(request.Message);

      return Results.Ok(new { response = response.Text });
  }
);

app.Run();

record ChatRequest(string Message);