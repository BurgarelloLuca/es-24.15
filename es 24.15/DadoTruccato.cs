using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._15
{
    internal class DadoTruccato: IDado
    {
        Random random = new Random();
        public int Faccia { get; set; }
        public float Probabilita { get; set; }
        public DadoTruccato(int faccia, float probabilita)
        {
            Faccia = faccia;
            Probabilita = probabilita;
        }
        public int Lancia()
        {
            int numero = random.Next(1, 7); 
            int fortuna = random.Next(1, 101); 
            if (fortuna <= Probabilita) 
            {
                numero = Faccia;
            }
            return numero;
        }
    }
}
