namespace dia_2005
{
    public class Gerente : Funcionario
    {
        public override double CalcularBonus()
        {
            return Salario * 0.20;
        }
    }
}