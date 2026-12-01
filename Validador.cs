using System;
using System.Globalization;
using System.Linq;

namespace ClientLab
{
    // Concentra as regras de validação: cada método ErroXxx devolve a mensagem de erro
    // (ou null quando o valor é permitido).
    static class Validador
    {
        static readonly CultureInfo pt = new CultureInfo("pt-BR");

        public static string SomenteDigitos(string texto)
        {
            return new string((texto ?? "").Where(char.IsDigit).ToArray());
        }

        public static string ErroNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "O nome não pode ficar vazio.";
            nome = nome.Trim();
            if (nome.Length < 3 || nome.Length > 100)
                return "O nome deve ter entre 3 e 100 caracteres.";
            if (nome.Contains(";") || nome.Any(char.IsControl))
                return "O nome não pode conter ponto e vírgula nem caracteres de controle.";
            return null;
        }

        public static string ErroCpf(string cpf)
        {
            string d = SomenteDigitos(cpf);
            if (d.Length != 11)
                return "O CPF deve ter 11 dígitos.";
            if (d.Distinct().Count() == 1)
                return "CPF inválido (todos os dígitos iguais).";

            int soma = 0;
            for (int i = 0; i < 9; i++) soma += (d[i] - '0') * (10 - i);
            int dv1 = soma % 11 < 2 ? 0 : 11 - soma % 11;

            soma = 0;
            for (int i = 0; i < 10; i++) soma += (d[i] - '0') * (11 - i);
            int dv2 = soma % 11 < 2 ? 0 : 11 - soma % 11;

            if (d[9] - '0' != dv1 || d[10] - '0' != dv2)
                return "CPF inválido (dígitos verificadores não conferem).";
            return null;
        }

        public static string ErroCnpj(string cnpj)
        {
            string d = SomenteDigitos(cnpj);
            if (d.Length != 14)
                return "O CNPJ deve ter 14 dígitos.";
            if (d.Distinct().Count() == 1)
                return "CNPJ inválido (todos os dígitos iguais).";

            int[] p1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] p2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma = 0;
            for (int i = 0; i < 12; i++) soma += (d[i] - '0') * p1[i];
            int dv1 = soma % 11 < 2 ? 0 : 11 - soma % 11;

            soma = 0;
            for (int i = 0; i < 13; i++) soma += (d[i] - '0') * p2[i];
            int dv2 = soma % 11 < 2 ? 0 : 11 - soma % 11;

            if (d[12] - '0' != dv1 || d[13] - '0' != dv2)
                return "CNPJ inválido (dígitos verificadores não conferem).";
            return null;
        }

        public static string ErroData(string texto)
        {
            DateTime data;
            if (!DateTime.TryParseExact((texto ?? "").Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                return "Data inválida. Use o formato dd/mm/aaaa (exemplo: 25/12/1990).";
            return ErroDataNascimento(data);
        }

        public static string ErroDataNascimento(DateTime data)
        {
            if (data.Date > DateTime.Today)
                return "A data de nascimento não pode estar no futuro.";
            if (data.Year < 1900)
                return "A data de nascimento deve ser a partir de 1900.";
            return null;
        }

        public static DateTime ConverterData(string texto)
        {
            return DateTime.ParseExact(texto.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        public static string ErroValor(string texto)
        {
            float v;
            if (!float.TryParse((texto ?? "").Trim(), NumberStyles.Float, pt, out v)
                || float.IsNaN(v) || float.IsInfinity(v))
                return "Valor inválido. Digite um número, por exemplo 2500,00.";
            if (v <= 0)
                return "O valor deve ser maior que zero.";
            if (v > 1000000000f)
                return "O valor é alto demais.";
            return null;
        }

        public static float ConverterValor(string texto)
        {
            return float.Parse(texto.Trim(), NumberStyles.Float, pt);
        }

        public static string FormatarCpf(string d)
        {
            return d.Length == 11
                ? d.Substring(0, 3) + "." + d.Substring(3, 3) + "." + d.Substring(6, 3) + "-" + d.Substring(9, 2)
                : d;
        }

        public static string FormatarCnpj(string d)
        {
            return d.Length == 14
                ? d.Substring(0, 2) + "." + d.Substring(2, 3) + "." + d.Substring(5, 3) + "/" + d.Substring(8, 4) + "-" + d.Substring(12, 2)
                : d;
        }
    }
}
