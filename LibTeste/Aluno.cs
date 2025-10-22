using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibTeste
{
     public class Aluno
    {
        private int ra;


        public void gravaRa(int ra)
        {
            this.ra = ra;
        }
        public int leRa()
        {
            return this.ra;
        }
    }
}
