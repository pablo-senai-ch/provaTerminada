using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dia_2005
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public void Apresentar()
        {
            Console.WriteLine($"o meu nome  {Nome} e minha idade é {Idade}");
        }
    }
}