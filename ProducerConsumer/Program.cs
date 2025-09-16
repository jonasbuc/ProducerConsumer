namespace ProducerConsumer
{
    /*
Producer/Consumer Program – Oversigt

Dette program demonstrerer et klassisk producer/consumer-mønster med flere tråde i C# (.NET 8).
Formålet er at simulere, at én eller flere producenter genererer data, som én eller flere forbrugere efterfølgende behandler.
Programmet sikrer trådsikkerhed og korrekt synkronisering mellem trådene.

Klasseoversigt og samspil:
- Program: Starter programmet og opretter et Scenario-objekt med ønskede parametre (antal varer, producenter, forbrugere, rapporteringsmode).
- Scenario: Styrer hele forløbet. Opretter og starter producer- og consumer-tråde, holder styr på hvor mange varer der er produceret og forbrugt, og rapporterer resultatet til sidst.
- Producer: Hver producer-tråd genererer et antal varer og lægger dem i en fælles BlockingCollection-kø. Trådsikkerhed sikres automatisk af køen.
- Consumer: Hver consumer-tråd tager varer ud af køen og "forbruger" dem. Forbruget tælles, og der kan rapporteres undervejs.
- ReportMode: Enum, der styrer om der skal udskrives detaljeret status (Verbose) eller køres i stilhed (Silent).

Trådsikkerhed:
- BlockingCollection bruges som kø, så producenter og forbrugere kan arbejde parallelt uden datakapløb.
- Udskrivning til konsollen er beskyttet med et lock, så output ikke bliver sammenfiltret.

Typisk forløb:
1. Programmet opretter et Scenario-objekt og kalder Run().
2. Scenario starter de ønskede antal producer- og consumer-tråde.
3. Producenter lægger varer i køen, forbrugere tager dem ud.
4. Når alle varer er produceret og forbrugt, rapporteres resultatet.

*/
    internal class Program
    {
        static void Main(string[] args)
        {
            // Example: 1000 items, 3 producers, 2 consumers, verbose reporting
            var scenario = new Scenario(
                itemsToProduce: 1000,
                producerCount: 3,
                consumerCount: 2,
                reportMode: ReportMode.Verbose
            );

            scenario.Run();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
