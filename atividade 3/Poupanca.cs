namespace dia_2005
{
    public class ContaPoupanca : ContaBancaria
    {
        public double Rendimento { get; set; } = 0.05;

        public void AplicarRendimento()
        {
            saldo += saldo * Rendimento;
        }
    }
}