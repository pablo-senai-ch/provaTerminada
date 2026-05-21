namespace dia_2005
{
    public class Diretorr : Pessoaa
    {
        public string? Setor { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome}, tenho {Idade} anos e trabalho no setor {Setor}");
        }
    }
}