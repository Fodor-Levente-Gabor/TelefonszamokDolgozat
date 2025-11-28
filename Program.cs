using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelefonszamokDolgozat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            { 
                List<string> telefonszamok= new List<string>();

                telefonszamok.Add("+36202775895");
                telefonszamok.Add("06203568987");
                telefonszamok.Add("(06)20/25582222");
                telefonszamok.Add("(0620/25582222");
                telefonszamok.Add("203568978+");
                telefonszamok.Add("nullahat202289578548");
                Console.Clear();
                Console.WriteLine("0 kilépés");
                Console.WriteLine("1 Mindent megjelenít");
                Console.WriteLine("2 Csak a számjegyeket tartalmazók");
                Console.WriteLine("3 Csak a 12 hosszúak");
                Console.WriteLine("4 Csak számjegyeket és +jelet tartalmazhat");
                Console.WriteLine("5 Csak azok jelenjenek meg amiben 6 - os szám van");
                Console.WriteLine("6 Csak számok és + jel, de csak elől lehet a + jel");
                Console.WriteLine("7 06 - al kezdődik");
                Console.WriteLine("8 (és vagy) jel van benne");

                string valaszt = Console.ReadLine();
                if (valaszt == "0")
                {
                    return;
                }
                else if (valaszt == "1")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        Console.WriteLine(telefonszam);
                    }
                }
                else if (valaszt == "2")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        bool jo = true;
                        foreach (char karakter in telefonszam)
                        {
                            if (!char.IsDigit(karakter))
                            { 
                                jo = false;
                            }
                        }
                        if (jo)
                        {
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "3")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        if (telefonszam.Length == 12)
                        { 
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "4")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        bool jo = true;
                        foreach (char karakter in telefonszam)
                        {
                            if (!char.IsDigit(karakter) && karakter != '+')
                            {
                                jo = false;
                            }
                        }
                        if (jo)
                        {
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "5")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        bool tartalmaz = false;
                        foreach (var karakter in telefonszam)
                        {
                            if (karakter == '6')
                            {
                                tartalmaz = true;
                            }
                        }
                        if (tartalmaz)
                        {
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "6")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        bool jo = true;
                        string ujTelfonszam = telefonszam.Substring(1);
                        foreach (var karakter in ujTelfonszam)
                        {
                            if (!char.IsDigit(karakter))
                            {
                                jo = false;
                            }
                            
                        }
                        if (telefonszam[0] == '+' && jo)
                        {
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "7")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        string elsoKetto = "";
                        for (int a = 0; a < 2; a++)
                        {
                            elsoKetto += telefonszam[a];
                        }
                        if (elsoKetto == "06")
                        { 
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                else if (valaszt == "8")
                {
                    Console.Clear();
                    foreach (var telefonszam in telefonszamok)
                    {
                        bool tartalmaz = false;
                        foreach (var karakter in telefonszam)
                        {
                            if (karakter == '(' || karakter == ')')
                            { 
                                tartalmaz = true;
                            }
                        }
                        if (tartalmaz)
                        { 
                            Console.WriteLine(telefonszam);
                        }
                    }
                }
                Console.ReadKey();
            }
        }
    }
}
