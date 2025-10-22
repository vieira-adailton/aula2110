using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibTeste;
namespace LibTeste
{
    internal class Program
    {
        static void Main(string[] args)

        {
            Pessoa p = new Pessoa();
            p.Nome = "Patati"; //
            //Console.WriteLine(p.lerNome()); //Grava o nome da pessoa.
            p.Endereco = "Paranapiacaba";
            Aluno a = new Aluno();

            Funcionario f = new Funcionario();

            f.Salario = 1000; //set
            Console.WriteLine(f.Salario); //get

        }
    }
}
