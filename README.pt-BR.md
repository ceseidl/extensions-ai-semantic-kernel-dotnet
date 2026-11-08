[English](README.md) | Português

# Microsoft.Extensions.AI, Semantic Kernel ou o SDK direto em .NET

A mesma funcionalidade (resumir um pedido chamando uma ferramenta de
entrega) escrita de três jeitos: SDK da OpenAI direto, `IChatClient`
do Microsoft.Extensions.AI com pipeline de middlewares, e Semantic
Kernel. O modelo é SIMULADO: sem rede, sem chave de API, a mesma saída
em toda execução.

Artigo: https://ceseidl.com.br/artigos/extensions-ai-semantic-kernel-dotnet/

## Estrutura

- `Demo`: as três versões, um `IChatClient` falso e um servidor falso
  compatível com a OpenAI (o SDK real roda sem internet).
- `Demo.Tests`: 5 testes xUnit.
- `Gotchas`: três armadilhas, cada uma com "before" e "after".
- `outputs`: as saídas reais usadas no artigo.

## Rodar

```bash
dotnet test
dotnet run --project Demo -- meai
dotnet run --project Gotchas -- tools before
```

Modos da `Demo`: `sdk`, `meai`, `swap`, `telemetry`, `sk`. Armadilhas:
`tools`, `order`, `kernel` com `before` ou `after`.

Nada aqui foi rodado contra um provedor real.
