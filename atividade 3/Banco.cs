namespace dia_2005
{
    public class ContaBancaria
    {
        public int Numero { get; set; }
        public string? Titular { get; set; }

        protected double saldo;

        public double GetSaldo()
        {
            return saldo;
        }

        public virtual void Depositar(double valor)
        {
            if (valor > 0)
            {
                saldo += valor;
            }
        }

        public virtual bool Sacar(double valor)
        {
            if (valor > 0 && saldo >= valor)
            {
                saldo -= valor;
                return true;
            }

            return false;
        }
    }
}