using System;

class WordClockCatala
{
    // Programa principal
    static void Main()
    {
        // 1. Variables per emmagatzemar l'hora i minuts
        int hores;
        int minuts;

        // 2. Demanar a l'usuari si vol iniciar el rellotge
        Console.WriteLine("Projecte Rellotge");
        Console.WriteLine("==================");
        Console.Write("Vols iniciar el rellotge? Si / No: ");
        string resposta = Console.ReadLine();

        // 3. Condicional per comprovar la resposta
        if (resposta == "si" || resposta == "Si")
        {
            Console.WriteLine("\nRellotge iniciat!");
            Console.WriteLine("------------------");

            // 4. Bucle while per mantenir el programa executant-se
            bool seguir = true;
            while (seguir)
            {
                // 5. Demanar hora i minuts a l'usuari (simula el temps)
                Console.Write("\nIntrodueix l'hora (0-23): ");
                string entradaHores = Console.ReadLine();
                Console.Write("Introdueix els minuts (0-59): ");
                string entradaMinuts = Console.ReadLine();

                // 6. Convertir les entrades a números
                hores = Convert.ToInt32(entradaHores);
                minuts = Convert.ToInt32(entradaMinuts);

                // 7. Comprovar si els valors són vàlids
                if (hores >= 0 && hores <= 23 && minuts >= 0 && minuts <= 59)
                {
                    // 8. Mostrar l'hora numèrica
                    Console.WriteLine($"\nHora introduïda: {hores:00}:{minuts:00}");

                    // 9. Convertir i mostrar l'hora en català
                    string horaText = ConvertirHoraAText(hores, minuts);
                    Console.WriteLine($"En català: {horaText}");
                }
                else
                {
                    Console.WriteLine("Hora no vàlida!");
                }

                // 10. Preguntar si vol continuar
                Console.Write("\nVols provar una altra hora?  Si / No: ");
                string continuar = Console.ReadLine();
                if (continuar == "no" || continuar == "No")
                {
                    seguir = false;
                }
            }

            Console.WriteLine("\nRellotge aturat. Fins aviat!");
        }
        else
        {
            Console.WriteLine("Programa finalitzat.");
        }

        // Esperar que l'usuari premi una tecla per sortir
        Console.WriteLine("\nPrem qualsevol tecla per sortir...");
        Console.ReadKey();
    }

    // Funció per convertir l'hora a text català
    static string ConvertirHoraAText(int hores, int minuts)
    {
        // Variables per emmagatzemar el text final
        string textHores;
        string textMinuts;

        // 11. Determinar l'hora en text (de 0 a 23 a català)
        int hora12;

        // Convertir hora 24h a 12h
        if (hores == 0)
        {
            hora12 = 12;
        }
        else if (hores > 12)
        {
            hora12 = hores - 12;
        }
        else
        {
            hora12 = hores;
        }

        // 12. Array per a les hores (tipus de dada compost)
        string[] nomsHores = {"dotze", "una", "dues", "tres", "quatre", "cinc",
                              "sis", "set", "vuit", "nou", "deu", "onze"};

        // Obtenir el text de l'hora
        if (hora12 >= 0 && hora12 < 12)
        {
            textHores = nomsHores[hora12];
        }
        else
        {
            textHores = nomsHores[0]; // dotze
        }

        // 13. Determinar els minuts múltiples de 5 més propers
        int minutsAproximats = minuts / 5;
        int resta = minuts % 5;

        // Aproximar al múltiple de 5 més proper
        if (resta > 2 && minutsAproximats < 11)
        {
            minutsAproximats++;
        }

        // 14. Array per als minuts
        string[] nomsMinuts = {"en punt", "cinc minuts", "deu minuts", "quart",
                               "vint minuts", "vint-i-cinc minuts", "mig"};

        // Obtenir el text dels minuts
        if (minutsAproximats >= 0 && minutsAproximats < 7)
        {
            textMinuts = nomsMinuts[minutsAproximats];
        }
        else
        {
            textMinuts = nomsMinuts[0];
        }

        // 15. Determinar el connector (passades / d'aquí a)
        string connector = "";
        if (minutsAproximats > 0 && minutsAproximats <= 6)
        {
            if (minutsAproximats <= 3)
            {
                connector = "passades ";
            }
            else
            {
                connector = "d'aquí a ";
                // Ajustar l'hora per "d'aquí a"
                int novaHora = hora12 + 1;
                if (novaHora > 11)
                {
                    novaHora = 0;
                }
                textHores = nomsHores[novaHora];
            }
        }

        // 16. Determinar si és "de la matinada", "del migdia", etc.
        string momentDia = "";
        if (hores >= 6 && hores < 12)
        {
            momentDia = " del matí";
        }
        else if (hores >= 12 && hores < 14)
        {
            momentDia = " del migdia";
        }
        else if (hores >= 14 && hores < 20)
        {
            momentDia = " de la tarda";
        }
        else
        {
            momentDia = " de la nit";
        }

        // 17. Construir la frase final
        string fraseFinal;

        if (minutsAproximats == 0)
        {
            fraseFinal = "És " + textHores + " " + textMinuts + momentDia;
        }
        else if (minutsAproximats == 6) // mig
        {
            fraseFinal = "És " + connector + textMinuts + " de " + textHores + momentDia;
        }
        else
        {
            fraseFinal = "Són " + connector + textMinuts + " de " + textHores + momentDia;
        }

        return fraseFinal;
    }
}