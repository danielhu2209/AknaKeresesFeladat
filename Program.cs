namespace Aknakeresesfeladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok;
            do
            {
                Console.Write("Oszlopok száma (5-70): ");
                oszlopok = Convert.ToInt32(Console.ReadLine());
            } while (oszlopok < 5 || oszlopok > 70);

            int sorok;
            do
            {
                Console.Write("Sorok száma (5-20): ");
                sorok = Convert.ToInt32(Console.ReadLine());
            } while (sorok < 5 || sorok > 20);

            int maxAkna = (sorok * oszlopok) / 10;
            Console.WriteLine($"Elhelyezhető aknák száma: 1 - {maxAkna}");

            int aknakSzama;
            do
            {
                Console.Write($"Aknák száma (1-{maxAkna}): ");
                aknakSzama = Convert.ToInt32(Console.ReadLine());
            } while (aknakSzama < 1 || aknakSzama > maxAkna);

            int[,] terkep = new int[sorok, oszlopok];
            Random veletlen = new Random();
            int lerakottAknak = 0;

            while (lerakottAknak < aknakSzama)
            {
                int sor = veletlen.Next(sorok);
                int oszlop = veletlen.Next(oszlopok);

                if (terkep[sor, oszlop] == 0)
                {
                    terkep[sor, oszlop] = 1;
                    lerakottAknak++;
                }
            }

            Console.WriteLine("A pálya elkészült, az aknák a helyükön vannak.");
        }
    }
}
