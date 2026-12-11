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

- `src/NetworkChallenge/Network.cs`: implementação da classe `Network`.
- `tests/NetworkChallenge.Tests/NetworkTests.cs`: testes unitários cobrindo conexões diretas, indiretas, desconexões e validações de erro.

## Métodos da classe `Network`

- `Network(int totalElements)`: inicializa a rede com a quantidade de elementos informada (de `1` até `N`).
- `connect(int a, int b)`: cria uma conexão direta entre dois elementos.
- `disconnect(int a, int b)`: remove uma conexão direta existente entre dois elementos.
- `query(int a, int b)`: retorna `true` se os elementos estiverem conectados (direta ou indiretamente) e `false` caso contrário.
- `levelConnection(int a, int b)`: retorna o menor nível de conexão entre dois elementos (`0` se não conectados, `1` se conectados diretamente, ou `>= 2` para conexões indiretas).

> This is a challenge by [Coodesh](https://coodesh.com/)
