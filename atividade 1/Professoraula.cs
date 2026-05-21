namespace dia_2005
{
    public class Professor : Pessoaa
    {
        public double Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome}, tenho {Idade} anos e ganho {Salario}");
        }
    }
}