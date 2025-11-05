using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("OPENAI_API_KEY environment variable is not set. Please set it and run again.");
    return;
}

var client = new OpenAIClient(new ApiKeyCredential(apiKey));
var chat = client.GetChatClient("gpt-4o-mini");

// Maintain the full conversation history
var messages = new List<ChatMessage>
{
    new SystemChatMessage("You are a concise assistant.")
};

Console.WriteLine("Type your message and press Enter. Submit a blank line to exit.\n");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Exiting...");
        break;
    }

    // Add user message to history
    messages.Add(new UserChatMessage(input));

    try
    {
        Console.Write("Assistant: \n");
        var sb = new StringBuilder();

        // Stream the assistant response so tokens are printed as they arrive
        await foreach (var update in chat.CompleteChatStreamingAsync(messages.ToArray()))
        {
            // Print incremental text parts as they arrive
            foreach (var part in update.ContentUpdate)
            {
                if (part.Kind == ChatMessageContentPartKind.Text && !string.IsNullOrEmpty(part.Text))
                {
                    Console.Write(part.Text);
                    sb.Append(part.Text);
                }
            }
        }

        Console.WriteLine("\n");

        // Add assistant message to history so context is preserved
        var assistantText = sb.ToString();
        messages.Add(new AssistantChatMessage(assistantText));
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}\n");
    }
}
