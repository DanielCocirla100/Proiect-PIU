using System;
using System.Collections;

namespace Proiect_PIU
{
    
    class Program
    { 
        static void Main(string[] args)
        {

            string optiune;

            ArrayList medicamente;
            IStocareData adminFarmacie = StocareFactory.administrareStocare();

            medicamente = adminFarmacie.GetMedicamente();

            do
            {
                Console.Clear();
                Console.WriteLine("\nAlegeti o optiune: \n" +
                    "A - Adaugare medicamnt\n" +
                    "F - Afisare lista medicamente\n" +
                    "E - Medicament cu nr cel mai mic de capsule\n" +
                    "S - Tablou scara\n" + 
                    "C - Cautare medicament\n" +
                    "X - Exit\n");
                optiune = Console.ReadLine();
                switch (optiune.ToUpper())
                {
                    case "A":
                        //citire
                        Console.WriteLine("Dati de la tastatura noul medicament, data de expirare, nr capsule");
                        string nou = Console.ReadLine();
                        Medicamente medic = new Medicamente(nou);
                        medicamente.Add(medic);
                        adminFarmacie.Add(medic);
                        break;

                    case "F":
                        //afisare
                        for (int i = 0; i < medicamente.Count; i++)
                        {
                            Console.WriteLine($"\nMedicamentul {i + 1}:\n {((Medicamente)medicamente[i]).ConversieLaSir()}");
                        }
                        break;

                    case "E":
                        int aux = ((Medicamente)medicamente[0]).nrcapsule;
                        int min = 0;
                        for(int i=1;i<medicamente.Count;i++)
                        {
                            if (aux > ((Medicamente)medicamente[i]).nrcapsule)
                                min = i;
                        }
                        Console.WriteLine(((Medicamente)medicamente[min]).ConversieLaSir());
                        break;

                    case "S":
                        //scara
                        string[][] tablouScara = new string[][]
                        {
                            new string[20], new string[20], new string[20], new string[20], new string[20], new string[20],
                            new string[20], new string[20], new string[20], new string[20], new string[20], new string[20],
                            new string[20], new string[20], new string[20], new string[20], new string[20], new string[20],
                            new string[20], new string[20], new string[20], new string[20], new string[20], new string[20],
                            new string[20], new string[20]
                        };
                        Console.WriteLine("adaugare in tablou scara(cuvinte separate prin spatiu");
                        string citire = Console.ReadLine();
                        string[] cuvinte = citire.Split(' ');
                        int[] poz = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                        for (int i = 0; i < cuvinte.Length; i++)
                        {
                            if (cuvinte[i][0] == 'a' || cuvinte[i][0] == 'A')
                            {
                                tablouScara[0][poz[0]] = cuvinte[i];
                                poz[0]++;
                            }
                            else if (cuvinte[i][0] == 'b' || cuvinte[i][0] == 'B')
                            {
                                tablouScara[1][poz[1]] = cuvinte[i];
                                poz[1]++;
                            }
                            else if (cuvinte[i][0] == 'c' || cuvinte[i][0] == 'C')
                            {
                                tablouScara[2][poz[2]] = cuvinte[i];
                                poz[2]++;
                            }
                            else if (cuvinte[i][0] == 'd' || cuvinte[i][0] == 'D')
                            {
                                tablouScara[3][poz[3]] = cuvinte[i];
                                poz[3]++;
                            }
                            else if (cuvinte[i][0] == 'E' || cuvinte[i][0] == 'e')
                            {
                                tablouScara[4][poz[4]] = cuvinte[i];
                                poz[4]++;
                            }
                            else if (cuvinte[i][0] == 'f' || cuvinte[i][0] == 'F')
                            {
                                tablouScara[5][poz[5]] = cuvinte[i];
                                poz[5]++;
                            }
                            else if (cuvinte[i][0] == 'g' || cuvinte[i][0] == 'G')
                            {
                                tablouScara[6][poz[6]] = cuvinte[i];
                                poz[6]++;
                            }
                            else if (cuvinte[i][0] == 'h' || cuvinte[i][0] == 'H')
                            {
                                tablouScara[7][poz[7]] = cuvinte[i];
                                poz[7]++;
                            }
                            else if (cuvinte[i][0] == 'i' || cuvinte[i][0] == 'I')
                            {
                                tablouScara[8][poz[8]] = cuvinte[i];
                                poz[8]++;
                            }
                            else if (cuvinte[i][0] == 'j' || cuvinte[i][0] == 'J')
                            {
                                tablouScara[9][poz[9]] = cuvinte[i];
                                poz[9]++;
                            }
                            else if (cuvinte[i][0] == 'k' || cuvinte[i][0] == 'K')
                            {
                                tablouScara[10][poz[10]] = cuvinte[i];
                                poz[10]++;
                            }
                            else if (cuvinte[i][0] == 'l' || cuvinte[i][0] == 'L')
                            {
                                tablouScara[11][poz[11]] = cuvinte[i];
                                poz[11]++;
                            }
                            else if (cuvinte[i][0] == 'm' || cuvinte[i][0] == 'M')
                            {
                                tablouScara[12][poz[12]] = cuvinte[i];
                                poz[12]++;
                            }
                            else if (cuvinte[i][0] == 'n' || cuvinte[i][0] == 'N')
                            {
                                tablouScara[13][poz[13]] = cuvinte[i];
                                poz[13]++;
                            }
                            else if (cuvinte[i][0] == 'o' || cuvinte[i][0] == 'O')
                            {
                                tablouScara[14][poz[14]] = cuvinte[i];
                                poz[14]++;
                            }
                            else if (cuvinte[i][0] == 'p' || cuvinte[i][0] == 'P')
                            {
                                tablouScara[15][poz[15]] = cuvinte[i];
                                poz[15]++;
                            }
                            else if (cuvinte[i][0] == 'q' || cuvinte[i][0] == 'Q')
                            {
                                tablouScara[16][poz[16]] = cuvinte[i];
                                poz[16]++;
                            }
                            else if (cuvinte[i][0] == 'r' || cuvinte[i][0] == 'R')
                            {
                                tablouScara[17][poz[17]] = cuvinte[i];
                                poz[17]++;
                            }
                            else if (cuvinte[i][0] == 's' || cuvinte[i][0] == 'S')
                            {
                                tablouScara[18][poz[18]] = cuvinte[i];
                                poz[18]++;
                            }
                            else if (cuvinte[i][0] == 't' || cuvinte[i][0] == 'T')
                            {
                                tablouScara[19][poz[19]] = cuvinte[i];
                                poz[19]++;
                            }
                            else if (cuvinte[i][0] == 'u' || cuvinte[i][0] == 'U')
                            {
                                tablouScara[20][poz[20]] = cuvinte[i];
                                poz[20]++;
                            }
                            else if (cuvinte[i][0] == 'v' || cuvinte[i][0] == 'V')
                            {
                                tablouScara[21][poz[21]] = cuvinte[i];
                                poz[21]++;
                            }
                            else if (cuvinte[i][0] == 'w' || cuvinte[i][0] == 'W')
                            {
                                tablouScara[22][poz[22]] = cuvinte[i];
                                poz[22]++;
                            }
                            else if (cuvinte[i][0] == 'x' || cuvinte[i][0] == 'X')
                            {
                                tablouScara[23][poz[23]] = cuvinte[i];
                                poz[23]++;
                            }
                            else if (cuvinte[i][0] == 'y' || cuvinte[i][0] == 'Y')
                            {
                                tablouScara[24][poz[24]] = cuvinte[i];
                                poz[24]++;
                            }
                            else if (cuvinte[i][0] == 'z' || cuvinte[i][0] == 'Z')
                            {
                                tablouScara[25][poz[25]] = cuvinte[i];
                                poz[25]++;
                            }
                            else
                                Console.WriteLine("Cuvantul nu poate fi stocat");
                        }
                        bool exists = true;
                        Console.WriteLine("Afisarea elementelor:");
                        for (int i = 0; i < 26; i++)
                        {
                            exists = false;
                            for (int j = 0; j < poz[i]; j++)
                            {
                                if (tablouScara[i][j] != string.Empty)
                                {
                                    Console.Write(tablouScara[i][j] + "\t");
                                    exists = true;
                                }
                            }
                            if (exists)
                                Console.WriteLine();
                        }
                        break;

                    case "C":
                        //cautarea unui medicament dupa nume - Lab3 - ex 2
                        bool gasit = false;
                        Console.Write("Ce medicament doriti sa cautati? ");
                        string caut = Console.ReadLine();
                        for (int i=0;i<= medicamente.Count; i++)
                        {
                            if ( (((Medicamente)medicamente[i]).nume)==caut)
                            {
                                Console.WriteLine("Medicament gasit");
                                gasit = true;
                                break;
                            }
                        }
                        if (gasit==false)
                        {
                            Console.WriteLine("Nu a fost gasit medicamenutl");
                        }
                        
                        break;

                    case "X":
                        break;

                    default:
                        Console.WriteLine("Alegeti alta varinata\n");
                        break;


                }
                Console.ReadKey();
            } while (optiune.ToUpper() != "X");
        }
    }
}
