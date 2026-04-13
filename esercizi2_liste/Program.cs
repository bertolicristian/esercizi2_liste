using System.Xml.Schema;

namespace esercizi2_liste
{
    internal class Program
    {
        static List<int> Indice(List<int> N)
        {
            List<int> N1 = new List<int>();
            for (int i = 0; i < N.Count; i++)
            {
                if (N[i] != i)
                {
                    N1.Add(N[i]);
                }
            }
            return N1;
        }

        static List<int> Spostamento(List<int> N1, int x)
        {
            List<int> spost = new List<int>();
            int indice = 0;

            for (int i = 0; i < N1.Count; i++)
            {
                indice = i + x;

                if (indice > N1.Count)
                {
                    indice = indice - i;

                    spost.Add(N1[indice]);
                }
                
            }
            return spost;
        }

        static void Main(string[] args)
        {
            List<int> N = new List<int>() { 0, 5, 2, 8, 4, 10, 6, 7 };

            List<int> es1 = Indice(N);

            foreach (int numeri in es1)
            {
                Console.Write($"[{numeri}] ");
            }

            List<int> N1 = new List<int>() { 1, 2, 3, 4, 5 };

            Console.WriteLine("\n\ndi quante posizioni vuoi spostare?");
            int x = Convert.ToInt32(Console.ReadLine());

            List<int> es2 = Spostamento(N1, x);

            foreach (int numeri in es2)
            {
                Console.Write($"[{numeri}] ");

            }
        }
    }
}
    

