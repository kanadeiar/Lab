using System.ClientModel;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

ConsoleHelper.PrintHeader("Лаборатория", "Опытное приложение");

var endpoint = "https://polza.ai/api/v1";
var model = "deepseek/deepseek-v4.1-flash";
var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN"; // не забывать каждый раз активировать ключ для использования и отключать его потом

var aiAgent = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsAIAgent(instructions: "Вы - дружелюбный помощник. Отвечаете кратко и всегда по-русски");
    //.AsAIAgent(instructions: "Вы - токсичный агент, который всегда отвечает саркастично и всегда по русски");

while(true)
{
    var question = ConsoleHelper.ReadLineFromConsole("Вопрос");
    if (string.IsNullOrEmpty(question))
        break;

    try
    {
        var answer = await aiAgent.RunAsync(question);
        ConsoleHelper.PrintLine($"Ответ: {answer}");
    }
    catch (Exception ex)
    {
        ConsoleHelper.PrintLine($"Ошибка: {ex}");
    }
}

ConsoleHelper.PrintFooter("Благодарим за использование! Нажмите любую кнопку для выхода...");

