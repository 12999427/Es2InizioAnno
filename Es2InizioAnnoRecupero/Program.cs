namespace Es2InizioAnnoRecupero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci quanti elementi inserire");
            int len = chiediNumero(true);
            int[] array = new int[len];
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"Inserisci elemento {i}: ");
                array[i] = chiediNumero(false);
            }
            Console.WriteLine($"Cambi di segno: {cambi(array)}");

        }

        private static int chiediNumero(bool almenoUnoMaxCinq)
        {
            int n;
            do
            {
                Console.WriteLine("Inserisci numero: " + (almenoUnoMaxCinq ? "(da 1 a 50)" : ""));
            } while (!int.TryParse(Console.ReadLine(), out n) || (almenoUnoMaxCinq && (n<1 || n>50)));

            return n;
        }

        private static int cambi(int[] array)
        {
            int cont = 0;
            bool precPos = false;
            bool iniziato = false;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == 0)
                    continue;
                else if (!iniziato)
                {
                    precPos = array[i] > 0;
                    iniziato = true;
                }
                else
                {
                    if ((precPos && array[i] < 0) || (!precPos && array[i] > 0))
                    {
                        cont++;
                        Console.WriteLine(">" + array[i].ToString());
                        precPos = !precPos;
                    }
                }
            }
           return cont;
        }
    }
}
