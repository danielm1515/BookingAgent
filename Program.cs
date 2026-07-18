using BookingAgent.Models;
using BookingAgent.Parsing;
using BookingAgent.Policies;
using Microsoft.Extensions.Logging;
using OpenAI;
using OpenAI.Chat;

// Observability: a warning-level console logger keeps the demo readable; the full
// step-by-step trail lives in the state's Audit Log.
using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
{
    builder.SetMinimumLevel(LogLevel.Warning).AddConsole();
});

ILogger logger = loggerFactory.CreateLogger("BookingAgent");

// Shared configuration read by several agents and the policy.
SharedParameters sharedParameters = new();

// The parser is backed by OpenAI, so an API key is required.
string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set the OPENAI_API_KEY environment variable to run the booking agent.");
    return;
}

OpenAIClient client = new(apiKey);
ChatClient chatClient = client.GetChatClient("gpt-4.1");
IBookingParser parser = new OpenAiBookingParser(chatClient);

// Build the assignment pipeline and the conversational controller around it.
BookingPipeline pipeline = new(
    new HotelBookingAgent(logger),
    new DocumentVerificationAgent(logger),
    new CodeReviewAgent(logger),
    new RiskAgent(logger),
    new BookingPolicy(logger),
    sharedParameters,
    logger);

BookingController controller = new(
    parser,
    pipeline,
    new HumanApprovalGate(logger),
    logger);

Console.WriteLine("Welcome to the Booking Demo Lab. How may I assist you today?");
Console.WriteLine("(type 'reset' to start over, 'exit' to quit)");

BookingState bookingState = new();

while (true)
{
    Console.Write("> ");
    string? userRequest = Console.ReadLine();

    if (userRequest is null ||
        userRequest.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
        userRequest.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (userRequest.Equals("reset", StringComparison.OrdinalIgnoreCase))
    {
        bookingState = new BookingState();
        Console.WriteLine("Booking state cleared.");
        continue;
    }

    if (string.IsNullOrWhiteSpace(userRequest))
    {
        Console.WriteLine("The message cannot be empty. Please try again.");
        continue;
    }

    BookingControllerResult result =
        await controller.ProcessRequestAsync(bookingState, userRequest);

    bookingState = result.State;

    Console.WriteLine();
    Console.WriteLine($"[status: {bookingState.BookingStatus} | risk: {bookingState.RiskScore}]");
    Console.WriteLine(result.Message);
    Console.WriteLine();
}
