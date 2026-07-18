# Booking Agent

A small multi-agent hotel-booking assistant written in C# (.NET 10). It takes a free-text
request, collects the details it needs over a short conversation, evaluates the request
through a deterministic policy pipeline, and confirms a booking.

## How it works

The design separates **conversation** from **evaluation**:

1. **Gather** — `BookingController` parses each message with an OpenAI-backed parser and
   accumulates the details. While anything required is still missing (destination, valid
   dates, adults, budget, name, email, phone) it simply asks for it. `RequiredInputs` lists
   what's still missing.
2. **Evaluate** — once the request is complete, `BookingPipeline` runs the fixed sequence
   of agents, writing an audit-log entry after every step:

   | Step | Agent | Responsibility |
   |------|-------|----------------|
   | 1 | Parse | Free text → structured fields |
   | 2 | `HotelBookingAgent` | Filter the catalogue by budget & free-cancellation |
   | 3 | `DocumentVerificationAgent` | Check the customer's contact details |
   | 4 | `CodeReviewAgent` | Technical validation (valid dates, budget > 0) |
   | 5 | `RiskAgent` | Score risk, flag human approval |
   | 6 | `BookingPolicy` | Pure state → decision (safety first) |

3. **Finalize** — when the policy says the booking may proceed, the customer picks a hotel
   and the booking is confirmed with a reference number. High-risk cases route through a
   `HumanApprovalGate`.

The policy is a pure function from state to a single decision, so *what the system decides*
is separate from *what it does* — and testable on its own.

## Running

The parser is backed by OpenAI, so an API key is required:

```bash
export OPENAI_API_KEY=sk-...   # PowerShell: $env:OPENAI_API_KEY = "sk-..."
dotnet run
```

Commands inside the chat: `reset` to start over, `exit` to quit.

## Requirements

- .NET 10 SDK
- An OpenAI API key (`OPENAI_API_KEY`)
