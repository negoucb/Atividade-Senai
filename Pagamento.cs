using System;

namespace ClientLab
{
    // Registro de um pagamento de imposto (gravado em dados/pagamentos.csv).
    class Pagamento
    {
        public string Documento;
        public string Tipo;
        public string Nome;
        public DateTime DataHora;
        public float Valor;
        public float Imposto;
        public float Total;
    }
}
