using BookingAgent.Models;
using BookingAgent.Parsing;
using OpenAI.Chat;
using System.Text.Json;

namespace BookingAgent.Parsing;

/// <summary>
/// LLM-backed parser. Requires an <c>OPENAI_API_KEY</c>.
/// </summary>
public sealed class OpenAiBookingParser : IBookingParser
{
    private readonly ChatClient _chatClient;

    public OpenAiBookingParser(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<ParsedBookingRequest> ParseAsync(
       BookingState state,
       string userRequest,
       CancellationToken cancellationToken = default)
    {
        List<ChatMessage> messages =
        [
            new SystemChatMessage("""
                You update an existing hotel booking request.

                Rules:
                - Preserve existing values unless the customer explicitly changes them.
                - Use the latest customer message to add or update information.
                - Do not mark an existing value as missing.
                - Do not invent information.
                - Dates must be returned as YYYY-MM-DD.
                - If a date does not include enough information, leave it null.
                - full_name, email and phone_number are the customer's contact details;
                  fill them only when the customer provides them, otherwise leave null.
                """),

            new UserChatMessage($"""
                Existing booking state:

                Destination: {state.Destination ?? "missing"}
                Check-in: {state.CheckIn?.ToString("yyyy-MM-dd") ?? "missing"}
                Check-out: {state.CheckOut?.ToString("yyyy-MM-dd") ?? "missing"}
                Adults: {state.Adults}
                Budget per night: {state.BudgetPerNight?.ToString() ?? "missing"}
                Preferences: {string.Join(", ", state.Preferences)}
                Full name: {state.FullName ?? "missing"}
                Email: {state.Email ?? "missing"}
                Phone number: {state.PhoneNumber ?? "missing"}

                Latest customer message:

                {userRequest}
                """)
        ];

        ChatCompletionOptions options = new()
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "booking_request",
                jsonSchema: BinaryData.FromBytes("""
                {
                  "type": "object",
                  "properties": {
                    "destination": { "type": ["string", "null"] },
                    "check_in": { "type": ["string", "null"] },
                    "check_out": { "type": ["string", "null"] },
                    "adults": { "type": ["integer", "null"] },
                    "budget_per_night": { "type": ["number", "null"] },
                    "preferences": { "type": "array", "items": { "type": "string" } },
                    "full_name": { "type": ["string", "null"] },
                    "email": { "type": ["string", "null"] },
                    "phone_number": { "type": ["string", "null"] },
                    "missing_fields": { "type": "array", "items": { "type": "string" } },
                    "confidence_score": { "type": "number", "minimum": 0, "maximum": 1 }
                  },
                  "required": [
                    "destination", "check_in", "check_out", "adults",
                    "budget_per_night", "preferences", "full_name", "email",
                    "phone_number", "missing_fields", "confidence_score"
                  ],
                  "additionalProperties": false
                }
                """u8.ToArray()),
                jsonSchemaIsStrict: true)
        };

        ChatCompletion completion =
            await _chatClient.CompleteChatAsync(
                messages,
                options,
                cancellationToken);

        string? json = completion.Content
            .FirstOrDefault()
            ?.Text;

        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidOperationException(
                "OpenAI returned an empty parser response.");
        }

        return JsonSerializer.Deserialize<ParsedBookingRequest>(json)
            ?? throw new InvalidOperationException(
                "Could not deserialize the parser response.");
    }
}
