using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._15
{
    internal class DadoNormale: IDado
    {  
        Random random = new Random();
        public DadoNormale()
        {
        }
        public int Lancia()
        {
            return random.Next(1, 7);
        }
    }
}

