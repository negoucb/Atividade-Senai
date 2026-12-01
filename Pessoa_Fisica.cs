namespace Atividade
{
    // Herança: Pessoa_Fisica herda tudo de Clientes (inclusive o Pagar_Imposto de 10%).
    class Pessoa_Fisica : Clientes
    {
        public string cpf { get; set; }
        public string rg { get; set; }
    }
}
