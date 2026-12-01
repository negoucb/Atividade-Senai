using System;

namespace ClientLab
{
    // Classe-pai (abstração): reúne o que todo cliente tem em comum.
    // É abstrata porque o sistema só trabalha com pessoa física ou jurídica.
    abstract class Clientes
    {
        public string nome { get; protected set; }

        // Encapsulamento: só a própria classe e as filhas alteram esses valores.
        public float valor { get; protected set; }
        public float valor_imposto { get; protected set; }
        public float total { get; protected set; }

        protected Clientes(string nome)
        {
            string erro = Validador.ErroNome(nome);
            if (erro != null) throw new ArgumentException(erro);
            this.nome = nome.Trim();
        }

        public abstract string Tipo { get; }          // "PF" ou "PJ"
        public abstract string Documento { get; }     // CPF ou CNPJ (somente dígitos)
        public abstract string Serializar();          // linha gravada no arquivo

        // virtual: as classes filhas podem reescrever (override). Regra padrão: 10%.
        public virtual void Pagar_Imposto(float v)
        {
            if (v <= 0) throw new ArgumentException("O valor deve ser maior que zero.");
            this.valor = v;
            this.valor_imposto = this.valor * 10 / 100;
            this.total = this.valor + this.valor_imposto;
        }
    }
}
