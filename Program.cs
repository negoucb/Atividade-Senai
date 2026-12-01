using System;
using System.Globalization;

namespace Atividade
{
    class Program
    {
        static void Main(string[] args)
        {
            // Cultura brasileira: valores digitados com vírgula (2500,00) e moeda em R$.
            CultureInfo pt = new CultureInfo("pt-BR");

            Console.WriteLine("Informar Nome");
            string var_nome = Console.ReadLine();

            Console.WriteLine("Informar Endereço");
            string var_endereco = Console.ReadLine();

            // Repete a pergunta até o usuário digitar f ou j.
            string var_tipo;
            do
            {
                Console.WriteLine("Pessoa Física (f) ou Jurídica (j) ?");
                var_tipo = (Console.ReadLine() ?? "").Trim().ToLower();
            } while (var_tipo != "f" && var_tipo != "j");

            Pessoa_Fisica pf = null;
            Pessoa_Juridica pj = null;
            Clientes cliente; // variável da classe-pai: recebe PF ou PJ

            if (var_tipo == "f")
            {
                pf = new Pessoa_Fisica();
                Console.WriteLine("Informar CPF:");
                pf.cpf = Console.ReadLine();
                Console.WriteLine("Informar RG:");
                pf.rg = Console.ReadLine();
                cliente = pf;
            }
            else
            {
                pj = new Pessoa_Juridica();
                Console.WriteLine("Informar CNPJ:");
                pj.cnpj = Console.ReadLine();
                Console.WriteLine("Informar IE:");
                pj.ie = Console.ReadLine();
                cliente = pj;
            }

            cliente.nome = var_nome;
            cliente.endereco = var_endereco;

            // Lê o valor da compra e só aceita número válido (não negativo).
            float val_pag;
            Console.WriteLine("Informar Valor de Compra:");
            while (!float.TryParse(Console.ReadLine(), NumberStyles.Float, pt, out val_pag) || val_pag < 0)
            {
                Console.WriteLine("Valor inválido. Digite um número, por exemplo 2500,00:");
            }

            // Polimorfismo: o mesmo comando calcula 10% (PF) ou 20% (PJ),
            // conforme o objeto que está dentro de "cliente".
            cliente.Pagar_Imposto(val_pag);

            if (var_tipo == "f")
            {
                Console.WriteLine("-------- Pessoa Física ---------");
            }
            else
            {
                Console.WriteLine("-------- Pessoa Jurídica ---------");
            }

            Console.WriteLine("Nome ..........: " + cliente.nome);
            Console.WriteLine("Endereço ......: " + cliente.endereco);

            if (var_tipo == "f")
            {
                Console.WriteLine("CPF ...........: " + pf.cpf);
                Console.WriteLine("RG ............: " + pf.rg);
            }
            else
            {
                Console.WriteLine("CNPJ ..........: " + pj.cnpj);
                Console.WriteLine("IE ............: " + pj.ie);
            }

            Console.WriteLine("Valor de Compra: " + cliente.valor.ToString("C", pt));
            Console.WriteLine("Imposto .......: " + cliente.valor_imposto.ToString("C", pt));
            Console.WriteLine("Total a Pagar .: " + cliente.total.ToString("C", pt));
        }
    }
}
