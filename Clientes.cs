namespace Atividade
{
    // Classe-pai: abstrai o que todo cliente tem em comum (abstração).
    class Clientes
    {
        public string nome { get; set; }
        public string endereco { get; set; }

        // Encapsulamento: só a própria classe e as classes filhas alteram esses valores.
        public float valor { get; protected set; }
        public float valor_imposto { get; protected set; }
        public float total { get; protected set; }

        // virtual: permite que as classes filhas reescrevam (override) o método.
        // Regra padrão: imposto de 10% sobre o valor (pessoa física).
        public virtual void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 10 / 100;
            this.total = this.valor + this.valor_imposto;
        }
    }
}
