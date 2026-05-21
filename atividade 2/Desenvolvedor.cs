namespace dia_2005
{
    public class Desenvolvedor : Funcionario
    {
        public override double CalcularBonus()
        {
            return Salario * 0.10;
        }
    }
}