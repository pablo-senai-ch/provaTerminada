using System;
using dia_2005;
using dia_2005.Jogo;
using dia_2005.Pedido;
// ContaCorrente conta = new ContaCorrente();



// conta.Numero = 1;
// conta.Depositar(1000);
// conta.ConsultarSaldo();
// conta.Sacar(1000);
// conta.ConsultarSaldo();

// Console.ReadKey();



// Aluno aluno = new Aluno();

// aluno.Nome = "Pablo";
// aluno.Idade = 17;
// aluno.Nota = 10;

// aluno.Apresentar();


/////////////// 2 //////////////
/// using System;
// using System.Collections.Generic;
// using dia_2005;


// List<Funcionario> funcionarios = new();

// funcionarios.Add(new Gerente { Nome = "Carlos", Salario = 5000 });
// funcionarios.Add(new Desenvolvedor { Nome = "Ana", Salario = 3000 });
// funcionarios.Add(new Estagiario { Nome = "João", Salario = 1500 });

// foreach (var f in funcionarios)
// {
//     Console.WriteLine($"Nome: {f.Nome}");
//     Console.WriteLine($"Salário: {f.Salario}");
//     Console.WriteLine($"Bônus: {f.CalcularBonus()}");
//     Console.WriteLine("------");
// }

////////////////////// 3 //////////////////

// class Program
// {
//     static void Main()
//     {
//         ContaCorrente cc = new ContaCorrente();

//         cc.Numero = 1;
//         cc.Titular = "Maria";

//         cc.Depositar(1000);
//         cc.Sacar(100);

//         Console.WriteLine("Saldo CC: " + cc.MostrarSaldo());

//         ContaPoupanca cp = new ContaPoupanca();

//         cp.Depositar(1000);
//         cp.RenderJuros();

//         Console.WriteLine("Saldo Poupança: " + cp.MostrarSaldo());
//     }
// }


////////////////////// 4 ////////////

// ===== Program.cs =====

class Program
{
    static void Main()
    {
        Guerreiro g = new Guerreiro();

        g.Nome = "Thor";
        g.Vida = 100;
        g.Ataque = 30;
        g.Espada = "Excalibur";

        g.Mostrar();

        Console.WriteLine();

        PedidoNormal normal = new PedidoNormal();
        normal.ValorTotal = 100;

        PedidoExpresso expresso = new PedidoExpresso();
        expresso.ValorTotal = 200;

        PedidoInternacional internacional = new PedidoInternacional();
        internacional.ValorTotal = 500;

        Console.WriteLine("Entrega Normal: " + normal.CalcularEntrega());
        Console.WriteLine("Entrega Expresso: " + expresso.CalcularEntrega());
        Console.WriteLine("Entrega Internacional: " + internacional.CalcularEntrega());

        Console.ReadLine();
    }
}