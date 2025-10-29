using System.Security.Cryptography;

namespace multipliCom
{
    internal class Program
    {
        static bool Multipli(int a, int b, int num)
        {
            int num1 = 0, num2 = 0;

            if (num % a == 0 && num % b == 0)
            {
                return true;
            }
            return false;

        }
        static int sommaTraR(int x, int y, int a, int b)
        {

            int somma = 0;

            for (int i = x; i <= y; i++)
            {
                if (Multipli(a, b, i) == true)
                {
                    somma = somma + i;
                }
            }
            return somma;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci il primo numero ");
            //chiedo i numeri
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("inserisci il secondo numero ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("inserisci il primo parametro ");
            //chiedo i parametri
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("inserisci il secondo parametro ");
            int y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("la somma dei multipli di  è: " + sommaTraR(x, y, a, b));
        }
    }
}
