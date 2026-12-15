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

            int semlegesitettAknak = 0;
            int lovesekSzama = 0;
            string eredmeny = "";
            bool jatekVege = false;

            while (!jatekVege)
            {
                double hatekonysag = 0;
                if (lovesekSzama > 0)
                {
                    hatekonysag = 100.0 * semlegesitettAknak / lovesekSzama;
                }

                Console.Clear();
                Console.WriteLine("AKNA SEMLEGESÍTÉS");
                Console.WriteLine($"Lövések: {lovesekSzama} | Megmaradt aknák: {aknakSzama - semlegesitettAknak} | Hatékonyság: {Math.Round(hatekonysag)}%");
                Console.WriteLine();
                Console.Write(eredmeny);

                int lovesX = 0;
                int lovesY = 0;

                while (lovesY == 0 && !jatekVege)
                {
                    if (lovesX == 0)
                    {
                        Console.Write("Lövés oszlopa: ");
                    }
                    else
                    {
                        Console.Write("Lövés sora: ");
                    }

                    string valasz = Console.ReadLine().ToLower();

                    if (valasz == "exit")
                    {
                        jatekVege = true;
                    }
                    else if (valasz == "map")
                    {
                        Console.Write("  ");
                        for (int oszlop = 0; oszlop < oszlopok; oszlop++)
                        {
                            Console.Write($"{oszlop + 1}".PadLeft(3));
                        }
                        Console.WriteLine();

                        for (int sor = 0; sor < sorok; sor++)
                        {
                            Console.Write($"{sor + 1}".PadLeft(2));
                            for (int oszlop = 0; oszlop < oszlopok; oszlop++)
                            {
                                if (terkep[sor, oszlop] == 2)
                                {
                                    Console.Write("  X");
                                }
                                else if (terkep[sor, oszlop] == 3)
                                {
                                    Console.Write("  o");
                                }
                                else
                                {
                                    Console.Write("  .");
                                }
                            }
                            Console.WriteLine();
                        }

                        Console.WriteLine(". érintetlen   o mellélövés   X találat");
                    }
                    else
                    {
                        int szam = int.Parse(valasz);

                        if (lovesX == 0)
                        {
                            if (szam >= 1 && szam <= oszlopok)
                            {
                                lovesX = szam;
                            }
                        }
                        else
                        {
                            if (szam >= 1 && szam <= sorok)
                            {
                                lovesY = szam;
                            }
                        }
                    }
                }

                if (jatekVege)
                {
                    Console.WriteLine("Kilépett a játékbol.");
                }
                else
                {
                    int x = lovesX - 1;
                    int y = lovesY - 1;
                    lovesekSzama++;
                    eredmeny = $"Lövés oszlopa: {lovesX}\nLövés sora: {lovesY}\n";

                    if (terkep[y, x] == 1)
                    {
                        terkep[y, x] = 2;
                        semlegesitettAknak++;

                        if (semlegesitettAknak == aknakSzama)
                        {
                            Console.WriteLine("Találat! Az akna semlegesitve");
                            Console.WriteLine("Gratulálok, győztél! Minden aknát semlegesitettél");
                            jatekVege = true;
                        }
                        else
                        {
                            eredmeny += "Találat! Az akna semlegesitve\n";
                        }
                    }
                    else if (terkep[y, x] == 2)
                    {
                        eredmeny += "Ezt az aknát már eltalalta!\n";
                    }
                    else
                    {
                        terkep[y, x] = 3;
                        eredmeny += "Üres mező\n";

                        int[] iranyY = new int[] { -1, -1, 0, 1, 1, 1, 0, -1 };
                        int[] iranyX = new int[] { 0, 1, 1, 1, 0, -1, -1, -1 };
                        string[] iranyNevek = new string[] { "északra", "északkeletre", "keletre", "délkeletre", "délre", "délnyugatra", "nyugatra", "északnyugatra" };
                        int eszleltAknak = 0;

                        for (int i = 0; i < 8; i++)
                        {
                            int celY = y + iranyY[i];
                            int celX = x + iranyX[i];

                            if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                            {
                                if (terkep[celY, celX] == 1)
                                {
                                    eredmeny += $"Akna {iranyNevek[i]}.\n";
                                    eszleltAknak++;
                                }
                            }
                        }

                        if (eszleltAknak == 0)
                        {
                            eredmeny += "A vizsgált mezőkön nincs akna\n";
                        }
                    }
                }
            }
        }
    }
}
