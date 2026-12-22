using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ConsoleAppDialogArchive.Sample;

public sealed class ResumableChatService
{
    private readonly AIAgent _tutor;
    private readonly IDialogArchive _archive;

    private static readonly JsonSerializerOptions _archiveFormat = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public ResumableChatService(IDialogArchive archive)
    {
        _archive = archive;

        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var instructions = """
Вы — куратор онлайн-курса и внимательный собеседник.
Запоминаете детали разговора и охотно к ним возвращаетесь.
Отвечайте кратко и только по-русски.
""";

        _tutor = new OpenAIClient(
          new ApiKeyCredential(apiKey),
          new OpenAIClientOptions { Endpoint = new Uri(endpoint) }
        )
          .GetChatClient(model)
          .AsIChatClient()
          .AsAIAgent(name: "CourseTutor", instructions: instructions);
    }

    public async Task<string> AnswerAsync(string dialogId, string studentMessage)
    {
        AgentSession session;

        string? storedJson = await _archive.LoadAsync(dialogId);

        if (!string.IsNullOrEmpty(storedJson))
        {
            using JsonDocument stored = JsonDocument.Parse(storedJson);
            session = await _tutor.DeserializeSessionAsync(stored.RootElement);
            Console.WriteLine($"[АРХИВ] Диалог {dialogId} восстановлен.");
        }
        else
        {
            session = await _tutor.CreateSessionAsync();
            Console.WriteLine($"[АРХИВ] Создан новый диалог {dialogId}.");
        }

        AgentResponse response = await _tutor.RunAsync(studentMessage, session);

        JsonElement updated = await _tutor.SerializeSessionAsync(session);
        await _archive.StoreAsync(
          dialogId,
          JsonSerializer.Serialize(updated, _archiveFormat)
        );

        return response.Text;
    }
}
