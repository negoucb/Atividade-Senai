using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ClientLab
{
    // Armazena os registros em arquivos de texto (CSV com ponto e vírgula).
    class Repositorio
    {
        static readonly CultureInfo inv = CultureInfo.InvariantCulture;
        static readonly Encoding utf8 = new UTF8Encoding(false);

        readonly string arquivoClientes;
        readonly string arquivoPagamentos;
        public string Pasta { get; private set; }
        public int LinhasIgnoradas { get; private set; }

        public Repositorio(string pasta)
        {
            Pasta = pasta;
            Directory.CreateDirectory(pasta);
            arquivoClientes = Path.Combine(pasta, "clientes.csv");
            arquivoPagamentos = Path.Combine(pasta, "pagamentos.csv");
        }

        public string CaminhoRelatorio { get { return Path.Combine(Pasta, "relatorio.html"); } }

        public List<Clientes> Carregar()
        {
            var lista = new List<Clientes>();
            LinhasIgnoradas = 0;
            if (!File.Exists(arquivoClientes)) return lista;

            foreach (string linha in File.ReadAllLines(arquivoClientes, utf8))
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                try { lista.Add(Desserializar(linha)); }
                catch (Exception) { LinhasIgnoradas++; } // linha corrompida: ignora
            }
            return lista;
        }

        static Clientes Desserializar(string linha)
        {
            string[] p = linha.Split(';');
            if (p.Length != 4) throw new FormatException("Linha com número de campos inválido.");
            if (p[0] == "PF")
                return new Pessoa_Fisica(p[1], p[2], Validador.ConverterData(p[3]));
            if (p[0] == "PJ")
                return new Pessoa_Juridica(p[1], p[2]);
            throw new FormatException("Tipo de cliente desconhecido.");
        }

        public void SalvarCliente(Clientes c)
        {
            File.AppendAllText(arquivoClientes, c.Serializar() + Environment.NewLine, utf8);
        }

        public void RegistrarPagamento(Clientes c)
        {
            string linha = string.Join(";",
                c.Documento, c.Tipo, c.nome,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", inv),
                c.valor.ToString("0.00", inv),
                c.valor_imposto.ToString("0.00", inv),
                c.total.ToString("0.00", inv));
            File.AppendAllText(arquivoPagamentos, linha + Environment.NewLine, utf8);
        }

        public List<Pagamento> CarregarPagamentos()
        {
            var lista = new List<Pagamento>();
            if (!File.Exists(arquivoPagamentos)) return lista;

            foreach (string linha in File.ReadAllLines(arquivoPagamentos, utf8))
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                try
                {
                    string[] p = linha.Split(';');
                    if (p.Length != 7) throw new FormatException();
                    lista.Add(new Pagamento
                    {
                        Documento = p[0],
                        Tipo = p[1],
                        Nome = p[2],
                        DataHora = DateTime.ParseExact(p[3], "yyyy-MM-dd HH:mm:ss", inv),
                        Valor = float.Parse(p[4], inv),
                        Imposto = float.Parse(p[5], inv),
                        Total = float.Parse(p[6], inv)
                    });
                }
                catch (Exception) { LinhasIgnoradas++; }
            }
            return lista;
        }
    }
}
