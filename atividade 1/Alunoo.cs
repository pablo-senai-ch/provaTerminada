namespace dia_2005
{
    public class Aluno : Pessoaa
    {
        public int Nota { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"O meu nome é {Nome}, minha idade é {Idade} e minha nota é {Nota}");
        }
    }
}