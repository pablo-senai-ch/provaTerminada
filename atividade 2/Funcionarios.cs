namespace dia_2005
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

        public virtual double CalcularBonus()
        {
            return 0;
        }

        public virtual void Mostrar()
        {
            Console.WriteLine($"{Nome} - Salário: {Salario}");
        }
    }
}