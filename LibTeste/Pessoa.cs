using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LibTeste
{
    public class Pessoa
    {
        private string nome;
        private string email;
        private string endereço;

       
        public string Nome
        {
            get { return nome; }

            set { nome = value; }
        }

        public string Email
        {
            get { return  email; }

            set { email = value; }
        }

        public string Endereco { get; set; } //Forma base de estruturar get e set em C#; funciona sem a declaração de variável.
    }
}
