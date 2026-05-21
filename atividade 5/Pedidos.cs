namespace dia_2005.Pedido
{
    public class Pedido
    {
        public double ValorTotal { get; set; }

        public virtual double CalcularEntrega()
        {
            return 0;
        }
    }
}