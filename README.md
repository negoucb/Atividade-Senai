# Sistema de controle de clientes (C# / POO)

Atividade SENAI – Codificação Back-End (SA2).

Sistema de console que cadastra um cliente (pessoa física ou jurídica), calcula o imposto sobre o valor da compra e mostra os dados e o total a pagar.

## Classes

- `Clientes` (classe-pai): nome, endereço, valor, valor_imposto, total e o método `Pagar_Imposto` (10%).
- `Pessoa_Fisica` : `Clientes` – acrescenta CPF e RG (imposto de 10%).
- `Pessoa_Juridica` : `Clientes` – acrescenta CNPJ e IE e reescreve (`override`) `Pagar_Imposto` (imposto de 20%).

## Conceitos de POO aplicados

- **Abstração:** classes que representam clientes do mundo real.
- **Herança:** `Pessoa_Fisica` e `Pessoa_Juridica` herdam de `Clientes`.
- **Polimorfismo:** `Pagar_Imposto` é `virtual` na classe-pai e `override` em `Pessoa_Juridica`.
- **Encapsulamento:** `valor`, `valor_imposto` e `total` usam `protected set`.

## Como executar

Requisitos: .NET SDK e Visual Studio Code (com a extensão C#).

```bash
dotnet run
```

Digite os valores com vírgula (exemplo: `2500,00`).

## Exemplo de execução

Pessoa física, compra de R$ 2.500,00: imposto de R$ 250,00 e total de R$ 2.750,00.
Pessoa jurídica, compra de R$ 35.000,00: imposto de R$ 7.000,00 e total de R$ 42.000,00.
