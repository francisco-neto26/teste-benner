# Network Challenge

Implementação em C# da classe `Network` para gerenciar conexões diretas e indiretas entre elementos e consultar o menor nível de conexão entre eles.

## Tecnologias utilizadas

- C#
- .NET 10
- xUnit

## Como instalar e executar

1. Clone o repositório:

```bash
git clone <url-do-repositorio>
cd teste-benner
```

2. Restaure as dependências e compile o projeto:

```bash
dotnet build
```

3. Execute os testes unitários:

```bash
dotnet test
```

## Estrutura

- `src/NetworkChallenge/Network.cs`: implementação da classe `Network` (`connect`, `disconnect`, `query` e `levelConnection`).
- `tests/NetworkChallenge.Tests/NetworkTests.cs`: testes unitários cobrindo conexões diretas, indiretas, desconexões e validações de erro.

> This is a challenge by [Coodesh](https://coodesh.com/)
