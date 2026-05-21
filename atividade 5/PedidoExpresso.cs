namespace dia_2005.Pedido
{
    public class PedidoExpresso : Pedido
    {
        public override double CalcularEntrega()
        {
            return 25;
        }
    }
}