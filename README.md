# ClientLab – Sistema de controle de clientes (C# / POO)

Situação-problema SENAI – Desenvolvimento de Sistema (Troppo para ClientLab).

Sistema de console que cadastra pessoas físicas e jurídicas, permite pagar impostos, grava tudo em arquivos e gera uma página HTML com os registros.

## Regras de negócio

- **Pessoa física:** nome, CPF e data de nascimento. Imposto de 10%.
- **Pessoa jurídica:** nome e CNPJ. Imposto de 20%.
- Registros gravados em arquivos de texto na pasta `dados/`:
  - `clientes.csv` – cadastros;
  - `pagamentos.csv` – pagamentos de impostos;
  - `relatorio.html` – página gerada pela opção 5 do menu.

## Tratamento de valores não permitidos

- Nome vazio, muito curto/longo ou com `;`.
- CPF e CNPJ com quantidade de dígitos errada, dígitos repetidos ou dígitos verificadores inválidos.
- CPF/CNPJ já cadastrado (sem duplicidade).
- Data de nascimento em formato inválido, no futuro ou anterior a 1900.
- Valor de imposto não numérico, zero, negativo ou exagerado.
- Opção de menu inválida e linhas corrompidas nos arquivos (ignoradas com aviso).

## Estrutura (POO)

| Arquivo | Papel |
|---|---|
| `Clientes.cs` | Classe-pai abstrata: nome, valor, valor_imposto, total e `Pagar_Imposto` (virtual) |
| `Pessoa_Fisica.cs` | Herda de `Clientes`; CPF e data de nascimento |
| `Pessoa_Juridica.cs` | Herda de `Clientes`; CNPJ e `Pagar_Imposto` com `override` (20%) |
| `Validador.cs` | Regras de validação |
| `Repositorio.cs` | Leitura e gravação nos arquivos |
| `RelatorioHtml.cs` | Gera a página HTML |
| `Program.cs` | Menu e entrada de dados |

Conceitos: **abstração** (classe abstrata `Clientes`), **herança**, **polimorfismo** (`Pagar_Imposto`), **encapsulamento** (`protected set` e `private set`).

## Como executar

Requisitos: .NET SDK e Visual Studio Code (extensão C#).

```bash
dotnet run
```

Digite valores com vírgula (exemplo: `2500,00`) e datas como `dd/mm/aaaa`.

Para testar, use números válidos, por exemplo CPF `529.982.247-25` e CNPJ `11.222.333/0001-81`.
