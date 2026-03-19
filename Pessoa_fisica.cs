namespace Atividade
{
    class Pessoa_Fisica : Clientes
    {
        public string cpf { get; set; }
        public string rg { get; set; }

        public override void Pagar_Imposto(float v)
        {
            valor = v;
            valor_imposto = valor * 0.10f;
            total = valor + valor_imposto;
        }
    }
}