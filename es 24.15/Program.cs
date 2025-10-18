namespace es_24._15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDado[] dadi = new IDado[5];
            dadi[0] = new DadoNormale();
            dadi[1] = new DadoNormale();
            dadi[2] = new DadoTruccato(6, 30);
            dadi[3] = new DadoTruccato(6, 30);
            dadi[4] = new DadoTruccato(6, 30);
            for (int i = 0; i < dadi.Length; i++)
            {
                Console.WriteLine($"Lancio del dado {i + 1}: {dadi[i].Lancia()}");
            }
        }
    }
}
