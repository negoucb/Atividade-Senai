namespace Atividade
{
    // Herança: Pessoa_Juridica herda de Clientes e acrescenta cnpj e ie.
    class Pessoa_Juridica : Clientes
    {
        public string cnpj { get; set; }
        public string ie { get; set; }

        // Polimorfismo: mesmo método da classe-pai, mas com imposto de 20%.
        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 20 / 100;
            this.total = this.valor + this.valor_imposto;
        }
    }
}
