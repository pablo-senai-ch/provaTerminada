namespace dia_2005.Jogo
{
    public class Personagem
    {
        public string? Nome;
        public int Vida;
        public int Ataque;

        public void Mostrar()
        {
            Console.WriteLine($"{Nome} | Vida: {Vida} | Ataque: {Ataque}");
        }
    }
}