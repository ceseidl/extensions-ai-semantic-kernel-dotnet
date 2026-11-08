English | [Português](README.pt-BR.md)

# Microsoft.Extensions.AI, Semantic Kernel or the SDK directly in .NET

The same feature (summarize an order, calling a shipping tool) written
three ways: the OpenAI SDK directly, `IChatClient` from
Microsoft.Extensions.AI with a middleware pipeline, and Semantic
Kernel. The model is SIMULATED: no network, no API key, the same
output on every run.

Article: https://ceseidl.com.br/en/artigos/extensions-ai-semantic-kernel-dotnet/

## Layout

- `Demo`: the three versions, a fake `IChatClient` and a fake
  OpenAI-compatible server (so the real OpenAI SDK runs offline).
- `Demo.Tests`: 5 xUnit tests (tool result in the summary, unknown
  order, two model round trips per tool call, audit sees every call,
  Kernel gives the same answer).
- `Gotchas`: three traps, each with a "before" and an "after":
  no function invocation, pipeline order, Kernel without a function
  choice behavior.
- `outputs`: the real outputs used in the article.

## Run

```bash
dotnet test
dotnet run --project Demo -- sdk
dotnet run --project Demo -- meai
dotnet run --project Demo -- swap
dotnet run --project Demo -- telemetry
dotnet run --project Demo -- sk
dotnet run --project Gotchas -- tools before
dotnet run --project Gotchas -- tools after
```

Other traps: `order before|after`, `kernel before|after`.

Packages: Microsoft.Extensions.AI 10.11.0, Microsoft.SemanticKernel
1.81.0, OpenAI 2.14.0. Nothing here was run against a real provider.
