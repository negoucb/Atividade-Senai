using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ClientLab
{
    class Program
    {
        static readonly CultureInfo pt = new CultureInfo("pt-BR");
        static Repositorio repo = new Repositorio("dados");
        static List<Clientes> clientes;

        static void Main(string[] args)
        {
            clientes = repo.Carregar();
            if (repo.LinhasIgnoradas > 0)
                Console.WriteLine("Aviso: " + repo.LinhasIgnoradas + " linha(s) inválida(s) do arquivo foram ignoradas.");

            string opcao;
            do
            {
                MostrarMenu();
                opcao = Ler("Escolha uma opção: ").Trim();
                switch (opcao)
                {
                    case "1": CadastrarPessoaFisica(); break;
                    case "2": CadastrarPessoaJuridica(); break;
                    case "3": ListarClientes(); break;
                    case "4": PagarImposto(); break;
                    case "5": GerarRelatorio(); break;
                    case "0": Console.WriteLine("Encerrando o sistema."); break;
                    default: Console.WriteLine("Opção inválida. Escolha um número do menu."); break;
                }
            } while (opcao != "0");
        }

        static void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== ClientLab - Controle de Clientes =====");
            Console.WriteLine("1 - Cadastrar pessoa física");
            Console.WriteLine("2 - Cadastrar pessoa jurídica");
            Console.WriteLine("3 - Listar clientes");
            Console.WriteLine("4 - Pagar imposto");
            Console.WriteLine("5 - Gerar página HTML (relatório)");
            Console.WriteLine("0 - Sair");
        }

        // Lê uma linha do console; se a entrada acabar, encerra o programa.
        static string Ler(string pergunta)
        {
            Console.Write(pergunta);
            string texto = Console.ReadLine();
            if (texto == null) Environment.Exit(0);
            return texto;
        }

        // Repete a pergunta até a resposta ser aceita pela regra de validação.
        static string LerValidado(string pergunta, Func<string, string> validar)
        {
            while (true)
            {
                string texto = Ler(pergunta);
                string erro = validar(texto);
                if (erro == null) return texto.Trim();
                Console.WriteLine("  Erro: " + erro);
            }
        }

        static bool Existe(string documento)
        {
            return clientes.Any(c => c.Documento == documento);
        }

        static void CadastrarPessoaFisica()
        {
            Console.WriteLine("--- Cadastro de pessoa física ---");
            string nome = LerValidado("Nome: ", Validador.ErroNome);
            string cpf = LerValidado("CPF: ", s =>
                Validador.ErroCpf(s) ??
                (Existe(Validador.SomenteDigitos(s)) ? "Já existe um cliente com esse CPF." : null));
            string data = LerValidado("Data de nascimento (dd/mm/aaaa): ", Validador.ErroData);

            var pf = new Pessoa_Fisica(nome, cpf, Validador.ConverterData(data));
            clientes.Add(pf);
            repo.SalvarCliente(pf);
            Console.WriteLine("Pessoa física cadastrada com sucesso.");
        }

        static void CadastrarPessoaJuridica()
        {
            Console.WriteLine("--- Cadastro de pessoa jurídica ---");
            string nome = LerValidado("Nome: ", Validador.ErroNome);
            string cnpj = LerValidado("CNPJ: ", s =>
                Validador.ErroCnpj(s) ??
                (Existe(Validador.SomenteDigitos(s)) ? "Já existe um cliente com esse CNPJ." : null));

            var pj = new Pessoa_Juridica(nome, cnpj);
            clientes.Add(pj);
            repo.SalvarCliente(pj);
            Console.WriteLine("Pessoa jurídica cadastrada com sucesso.");
        }

        static void ListarClientes()
        {
            Console.WriteLine("--- Clientes cadastrados ---");
            if (clientes.Count == 0)
            {
                Console.WriteLine("Nenhum cliente cadastrado.");
                return;
            }

            foreach (Pessoa_Fisica pf in clientes.OfType<Pessoa_Fisica>())
                Console.WriteLine("[PF] " + pf.nome + " | CPF: " + Validador.FormatarCpf(pf.cpf) +
                                  " | Nascimento: " + pf.data_nascimento.ToString("dd/MM/yyyy", pt));

            foreach (Pessoa_Juridica pj in clientes.OfType<Pessoa_Juridica>())
                Console.WriteLine("[PJ] " + pj.nome + " | CNPJ: " + Validador.FormatarCnpj(pj.cnpj));
        }

        static void PagarImposto()
        {
            Console.WriteLine("--- Pagamento de imposto ---");
            if (clientes.Count == 0)
            {
                Console.WriteLine("Nenhum cliente cadastrado. Cadastre um cliente primeiro.");
                return;
            }

            string doc = Validador.SomenteDigitos(Ler("Informe o CPF ou CNPJ do cliente: "));
            Clientes cliente = clientes.FirstOrDefault(c => c.Documento == doc);
            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado.");
                return;
            }

            string texto = LerValidado("Valor da compra: ", Validador.ErroValor);
            float valor = Validador.ConverterValor(texto);

            // Polimorfismo: 10% para pessoa física, 20% para pessoa jurídica.
            cliente.Pagar_Imposto(valor);
            repo.RegistrarPagamento(cliente);

            Console.WriteLine("-------- " + (cliente.Tipo == "PF" ? "Pessoa Física" : "Pessoa Jurídica") + " ---------");
            Console.WriteLine("Nome ..........: " + cliente.nome);
            Console.WriteLine("Valor de Compra: " + cliente.valor.ToString("C", pt));
            Console.WriteLine("Imposto .......: " + cliente.valor_imposto.ToString("C", pt));
            Console.WriteLine("Total a Pagar .: " + cliente.total.ToString("C", pt));
            Console.WriteLine("Pagamento registrado em arquivo.");
        }

        static void GerarRelatorio()
        {
            RelatorioHtml.Gerar(repo.CaminhoRelatorio, clientes, repo.CarregarPagamentos());
            Console.WriteLine("Página HTML gerada em: " + Path.GetFullPath(repo.CaminhoRelatorio));
        }
    }
}
