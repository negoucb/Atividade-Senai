using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace ClientLab
{
    // Linguagem de marcação: gera uma página HTML com os cadastros e pagamentos.
    static class RelatorioHtml
    {
        static readonly CultureInfo pt = new CultureInfo("pt-BR");

        static string H(string texto) { return WebUtility.HtmlEncode(texto); }

        public static void Gerar(string caminho, List<Clientes> clientes, List<Pagamento> pagamentos)
        {
            var pfs = clientes.OfType<Pessoa_Fisica>().ToList();
            var pjs = clientes.OfType<Pessoa_Juridica>().ToList();
            float totalImpostos = pagamentos.Sum(p => p.Imposto);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"pt-BR\">");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset=\"utf-8\">");
            sb.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
            sb.AppendLine("<title>ClientLab - Controle de Clientes</title>");
            sb.AppendLine(@"<style>
  body { font-family: Arial, Helvetica, sans-serif; margin: 0; background: #f4f6f9; color: #222; }
  header { background: #1f3a5f; color: #fff; padding: 24px 32px; }
  header h1 { margin: 0 0 4px; font-size: 26px; }
  header p { margin: 0; opacity: .85; }
  main { max-width: 960px; margin: 24px auto; padding: 0 16px; }
  .resumo { display: flex; gap: 16px; flex-wrap: wrap; margin-bottom: 24px; }
  .card { flex: 1; min-width: 180px; background: #fff; border-radius: 8px; padding: 16px; box-shadow: 0 1px 3px rgba(0,0,0,.12); }
  .card span { display: block; font-size: 13px; color: #666; }
  .card strong { font-size: 24px; }
  h2 { color: #1f3a5f; border-bottom: 2px solid #1f3a5f; padding-bottom: 4px; }
  table { width: 100%; border-collapse: collapse; background: #fff; margin-bottom: 24px; }
  th, td { text-align: left; padding: 8px 10px; border-bottom: 1px solid #e1e5ea; }
  th { background: #e8eef6; }
  td.num, th.num { text-align: right; }
  .vazio { color: #777; font-style: italic; }
  footer { text-align: center; color: #777; font-size: 12px; padding: 16px; }
</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<header>");
            sb.AppendLine("<h1>ClientLab &ndash; Controle de Clientes</h1>");
            sb.AppendLine("<p>Sistema desenvolvido pela Troppo</p>");
            sb.AppendLine("</header>");
            sb.AppendLine("<main>");

            sb.AppendLine("<section class=\"resumo\">");
            sb.AppendLine("<div class=\"card\"><span>Pessoas físicas</span><strong>" + pfs.Count + "</strong></div>");
            sb.AppendLine("<div class=\"card\"><span>Pessoas jurídicas</span><strong>" + pjs.Count + "</strong></div>");
            sb.AppendLine("<div class=\"card\"><span>Pagamentos registrados</span><strong>" + pagamentos.Count + "</strong></div>");
            sb.AppendLine("<div class=\"card\"><span>Total de impostos</span><strong>" + H(totalImpostos.ToString("C", pt)) + "</strong></div>");
            sb.AppendLine("</section>");

            sb.AppendLine("<h2>Pessoas físicas</h2>");
            if (pfs.Count == 0) sb.AppendLine("<p class=\"vazio\">Nenhuma pessoa física cadastrada.</p>");
            else
            {
                sb.AppendLine("<table><thead><tr><th>Nome</th><th>CPF</th><th>Data de nascimento</th></tr></thead><tbody>");
                foreach (var c in pfs)
                    sb.AppendLine("<tr><td>" + H(c.nome) + "</td><td>" + H(Validador.FormatarCpf(c.cpf)) + "</td><td>" +
                                  c.data_nascimento.ToString("dd/MM/yyyy", pt) + "</td></tr>");
                sb.AppendLine("</tbody></table>");
            }

            sb.AppendLine("<h2>Pessoas jurídicas</h2>");
            if (pjs.Count == 0) sb.AppendLine("<p class=\"vazio\">Nenhuma pessoa jurídica cadastrada.</p>");
            else
            {
                sb.AppendLine("<table><thead><tr><th>Nome</th><th>CNPJ</th></tr></thead><tbody>");
                foreach (var c in pjs)
                    sb.AppendLine("<tr><td>" + H(c.nome) + "</td><td>" + H(Validador.FormatarCnpj(c.cnpj)) + "</td></tr>");
                sb.AppendLine("</tbody></table>");
            }

            sb.AppendLine("<h2>Pagamentos de impostos</h2>");
            if (pagamentos.Count == 0) sb.AppendLine("<p class=\"vazio\">Nenhum pagamento registrado.</p>");
            else
            {
                sb.AppendLine("<table><thead><tr><th>Data</th><th>Cliente</th><th>Tipo</th><th class=\"num\">Valor</th><th class=\"num\">Imposto</th><th class=\"num\">Total</th></tr></thead><tbody>");
                foreach (var p in pagamentos)
                    sb.AppendLine("<tr><td>" + p.DataHora.ToString("dd/MM/yyyy HH:mm", pt) + "</td><td>" + H(p.Nome) + "</td><td>" +
                                  (p.Tipo == "PF" ? "Pessoa física" : "Pessoa jurídica") + "</td><td class=\"num\">" +
                                  H(p.Valor.ToString("C", pt)) + "</td><td class=\"num\">" +
                                  H(p.Imposto.ToString("C", pt)) + "</td><td class=\"num\">" +
                                  H(p.Total.ToString("C", pt)) + "</td></tr>");
                sb.AppendLine("</tbody></table>");
            }

            sb.AppendLine("</main>");
            sb.AppendLine("<footer>Gerado em " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", pt) + "</footer>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(caminho, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
