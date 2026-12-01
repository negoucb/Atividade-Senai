using System;
using System.Globalization;

namespace ClientLab
{
    // Herança: Pessoa_Fisica herda de Clientes (inclusive o Pagar_Imposto de 10%).
    class Pessoa_Fisica : Clientes
    {
        public string cpf { get; private set; }
        public DateTime data_nascimento { get; private set; }

        public Pessoa_Fisica(string nome, string cpf, DateTime data_nascimento) : base(nome)
        {
            string erro = Validador.ErroCpf(cpf) ?? Validador.ErroDataNascimento(data_nascimento);
            if (erro != null) throw new ArgumentException(erro);
            this.cpf = Validador.SomenteDigitos(cpf);
            this.data_nascimento = data_nascimento.Date;
        }

        public override string Tipo { get { return "PF"; } }
        public override string Documento { get { return cpf; } }

        public override string Serializar()
        {
            return "PF;" + nome + ";" + cpf + ";" +
                   data_nascimento.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }
}
