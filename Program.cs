using System.Text;

namespace GIK299_L2_Labbgrupp38;

class Program
{
    static void Main(string[] args)
    {
        // Så att °, å, ä och ö visas rätt i terminalen.
        Console.OutputEncoding = Encoding.UTF8;

        // Skapa objektet – konstruktorn fyller arrayen.
        Temperaturanalys maj = new Temperaturanalys();

        // User story 1: alla dagar.
        maj.SkrivUtAllaDagar();

        // User story 2: medeltemperatur.
        double medel = maj.BeraknaMedeltemperatur();
        Console.WriteLine($"Medeltemperatur: {medel:F1} °C");

        // User story 5: median.
        double median = maj.BeraknaMedian();
        Console.WriteLine($"Median: {median:F1} °C");

        // User story 3: varmaste dagen/dagarna.
        List<int> varmaste = maj.HittaVarmasteDagar();
        Console.WriteLine("Varmaste dagen/dagarna:");
        foreach (int dag in varmaste)
        {
            Console.WriteLine($"  {dag} maj: {maj.HamtaTemperatur(dag):F1} °C");
        }

        // User story 4: kallaste dagen/dagarna.
        List<int> kallaste = maj.HittaKallasteDagar();
        Console.WriteLine("Kallaste dagen/dagarna:");
        foreach (int dag in kallaste)
        {
            Console.WriteLine($"  {dag} maj: {maj.HamtaTemperatur(dag):F1} °C");
        }

        // User story 9: vanligaste temperaturen.
        maj.SkrivUtVanligasteTemperatur();

        // User story 6: sortera stigande eller fallande.
        Console.Write("Sortera stigande (S) eller fallande (F)? ");
        string? val = Console.ReadLine();
        while (val != "S" && val != "s" && val != "F" && val != "f")
        {
            Console.Write("Skriv S eller F: ");
            val = Console.ReadLine();
        }
        bool stigande = (val == "S" || val == "s");
        maj.SkrivUtSorterat(stigande);

        // User story 1 igen: visar att ordningen per dag är oförändrad.
        maj.SkrivUtAllaDagar();// User story 7: fråga efter ett tal och visa varmare dagar.
        double troskel;
        Console.Write("Ange tröskelvärde (t.ex. 12,5): ");
        while (!double.TryParse(Console.ReadLine(), out troskel))
        {
            Console.Write("Det var inget tal, försök igen: ");
        }
        maj.SkrivUtDagarOver(troskel);

        // User story 8: ange en dag och se dagen före, dagen och dagen efter.
        int valdDag;
        Console.Write("Ange en dag i maj (1-31): ");
        while (!int.TryParse(Console.ReadLine(), out valdDag) || valdDag < 1 || valdDag > 31)
        {
            Console.Write("Ogiltig dag. Skriv ett heltal mellan 1 och 31: ");
        }
        maj.SkrivUtDagMedGrannar(valdDag);
    }
}