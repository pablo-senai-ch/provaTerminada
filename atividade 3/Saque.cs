namespace dia_2005
{
    public class ContaCorrente : ContaBancaria
    {
        public double TaxaSaque { get; set; } = 2.0;

        public override bool Sacar(double valor)
        {
            double total = valor + TaxaSaque;

            if (saldo >= total)
            {
                saldo -= total;
                return true;
            }

            return false;
        }
    }
}