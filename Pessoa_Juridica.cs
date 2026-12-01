using System;

namespace ClientLab
{
    // Herança: Pessoa_Juridica herda de Clientes e acrescenta o CNPJ.
    class Pessoa_Juridica : Clientes
    {
        public string cnpj { get; private set; }

        public Pessoa_Juridica(string nome, string cnpj) : base(nome)
        {
            string erro = Validador.ErroCnpj(cnpj);
            if (erro != null) throw new ArgumentException(erro);
            this.cnpj = Validador.SomenteDigitos(cnpj);
        }

        public override string Tipo { get { return "PJ"; } }
        public override string Documento { get { return cnpj; } }

        public override string Serializar()
        {
            return "PJ;" + nome + ";" + cnpj + ";";
        }

        // Polimorfismo: mesmo método da classe-pai, mas com imposto de 20%.
        public override void Pagar_Imposto(float v)
        {
            if (v <= 0) throw new ArgumentException("O valor deve ser maior que zero.");
            this.valor = v;
            this.valor_imposto = this.valor * 20 / 100;
            this.total = this.valor + this.valor_imposto;
        }
    }
}
