using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

 namespace ContaCorrente
{
    public class ContaCorrente
    {
        public int Numero { get; set; }
        public decimal  Saldo { get; set; }

        public void ConsultarSaldo()
        {
            Console.WriteLine(Saldo);
        }
    }
}