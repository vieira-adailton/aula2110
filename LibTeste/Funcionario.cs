using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibTeste
{
    public class Funcionario : Pessoa
    {
        private double salario;
        private string senha;

        public string Senha
        {

            set { senha = value; }
        }

        public double Salario
        {
            get { return salario; } //'pega'

            set
            {
                if (value < 1518)
                {
                    Console.WriteLine("Salário menor que o mínimo, atualizado para o mínimo atual");
                    this.salario = 1518;
                }
                else
                {
                    salario = value;
                } //definir
            }
        }
    }
}
    

