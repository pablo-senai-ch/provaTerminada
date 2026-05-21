namespace dia_2005
{
    public class Estagiario : Funcionario
    {
        public override double CalcularBonus()
        {
            return Salario * 0.05;
        }
    }
}