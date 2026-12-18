namespace GIK299_L2_Labbgrupp38;

internal class Temperaturanalys
{
    // Fält: en temperatur per dag i maj. Index 0 = 1 maj, index 30 = 31 maj.
    private double[] temperaturer = new double[31];

    // Konstruktor: körs automatiskt när objektet skapas med new.
    // Motivering: Vi slumpar fram temperaturerna eftersom vi inte har riktiga
    // mätvärden, och vi får snabbt ny testdata varje gång programmet körs.
    public Temperaturanalys()
    {
        Random slump = new Random();

        for (int i = 0; i < temperaturer.Length; i++)
        {
            double temp = slump.NextDouble() * 20;   // ett tal mellan 0 och 20
            temperaturer[i] = Math.Round(temp, 1);   // avrunda till en decimal
        }
    }

    // User story 1: skriv ut temperaturen för varje dag.
    public void SkrivUtAllaDagar()
    {
        Console.WriteLine("Temperaturer i maj:");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            int dag = i + 1;   // index 0 = dag 1
            Console.WriteLine($"{dag} maj: {temperaturer[i]:F1} °C");
        }
    }

    // User story 2: räkna ut medeltemperaturen.
    public double BeraknaMedeltemperatur()
    {
        double summa = 0;

        foreach (double temp in temperaturer)
        {
            // Lägg ihop alla temperaturer
            summa += temp;
        }

        return summa / temperaturer.Length;
    }

    // User story 3 (steg 1): hitta den högsta temperaturen i maj.
    public double HittaHogstaTemperatur()
    {
        // Börja med första dagens temperatur som "högsta hittills".
        // (Inte 0 – då blir det fel om alla dagar har minusgrader.)
        double hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            // Är dagens temperatur högre än den högsta hittills? Då byter vi.
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        return hogsta;
    }

    // User story 3 (steg 2): hitta ALLA dagar som har den högsta temperaturen.
    // Flera dagar kan ha samma högsta värde – då ska alla visas.
    public List<int> HittaVarmasteDagar()
    {
        double hogsta = HittaHogstaTemperatur();
        List<int> dagar = new List<int>();

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                dagar.Add(i + 1);   // index → dagnummer
            }
        }

        return dagar;
    }

    // Hjälpmetod: hämta temperaturen för en viss dag (1–31).
    public double HamtaTemperatur(int dag)
    {
        return temperaturer[dag - 1];   // dag 1 ligger på index 0
    }

    // User story 8: visa dagen före, den valda dagen och dagen efter.
    // 1 maj har ingen dag före och 31 maj har ingen dag efter.
    public void SkrivUtDagMedGrannar(int dag)
    {
        // Dagen före – finns bara om dagen är 2 maj eller senare.
        if (dag > 1)
        {
            Console.WriteLine($"  Dagen före:  {dag - 1} maj: {HamtaTemperatur(dag - 1):F1} °C");
        }
        else
        {
            Console.WriteLine("  Dagen före:  (ingen – 1 maj är första dagen)");
        }

        // Den valda dagen.
        Console.WriteLine($"  Vald dag:    {dag} maj: {HamtaTemperatur(dag):F1} °C");

        // Dagen efter – finns bara om dagen är 30 maj eller tidigare.
        if (dag < temperaturer.Length)
        {
            Console.WriteLine($"  Dagen efter: {dag + 1} maj: {HamtaTemperatur(dag + 1):F1} °C");
        }
        else
        {
            Console.WriteLine("  Dagen efter: (ingen – 31 maj är sista dagen)");
        }
        
    }
// User story 6: skriv ut temperaturerna sorterade, stigande eller fallande.
    // Vi sorterar KOPIOR – originalarrayen ändras inte, så US 1 och US 8
    // visar fortfarande rätt temperatur för rätt dag efter sorteringen.
    public void SkrivUtSorterat(bool stigande)
    {
        // Kopia av temperaturerna + en array med dagnumret för varje plats.
        double[] sorteradeTemp = new double[temperaturer.Length];
        int[] dagar = new int[temperaturer.Length];

        for (int i = 0; i < temperaturer.Length; i++)
        {
            sorteradeTemp[i] = temperaturer[i];
            dagar[i] = i + 1;
        }

        // Sortera temperaturerna – dagarna flyttas med i samma ordning,
        // så varje temperatur behåller sin dag.
        Array.Sort(sorteradeTemp, dagar);

        // Fallande = vänd på ordningen.
        if (!stigande)
        {
            Array.Reverse(sorteradeTemp);
            Array.Reverse(dagar);
        }

        string riktning = stigande ? "stigande" : "fallande";
        Console.WriteLine($"Temperaturer sorterade ({riktning}):");

        for (int i = 0; i < sorteradeTemp.Length; i++)
        {
            Console.WriteLine($"  {dagar[i]} maj: {sorteradeTemp[i]:F1} °C");
        }
    }
    // User story 5: räkna ut medianen, det mittersta värdet när
    // temperaturerna står i storleksordning.
    public double BeraknaMedian()
    {
        // Sortera en KOPIA, så att dagarnas ordning i originalet inte ändras.
        double[] kopia = new double[temperaturer.Length];
        Array.Copy(temperaturer, kopia, temperaturer.Length);
        Array.Sort(kopia);

        // 31 dagar: 31 / 2 = 15 (heltalsdivision). Index 15 är det 16:e
        // värdet, med 15 värden före och 15 värden efter.
        int mitten = kopia.Length / 2;
        return kopia[mitten];
    }
    // User story 7: visa alla dagar som är varmare än ett visst tal.
    public void SkrivUtDagarOver(double troskelvarde)
    {
        Console.WriteLine($"Dagar varmare än {troskelvarde:F1} °C:");
        int antal = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > troskelvarde)
            {
                int dag = i + 1;
                Console.WriteLine($"  {dag} maj: {temperaturer[i]:F1} °C");
                antal++;
            }
        }

        if (antal == 0)
        {
            Console.WriteLine("  Ingen dag var varmare än det.");
        }
    }

    // User story 4 (steg 1): hitta den lägsta temperaturen i maj.
    public double HittaLagstaTemperatur()
    {
        // Börja med första dagens temperatur som "lägsta hittills".
        double lagsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            // Är dagens temperatur lägre än den lägsta hittills? Då byter vi.
            if (temperaturer[i] < lagsta)
            {
                lagsta = temperaturer[i];
            }
        }

        return lagsta;
    }

    // User story 4 (steg 2): hitta ALLA dagar som har den lägsta temperaturen.
    // Flera dagar kan ha samma lägsta värde – då ska alla visas.
    public List<int> HittaKallasteDagar()
    {
        double lagsta = HittaLagstaTemperatur();
        List<int> dagar = new List<int>();

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == lagsta)
            {
                dagar.Add(i + 1);   // index → dagnummer
            }
        }

        return dagar;
    }

    // User story 9: visa den/de vanligaste temperaturerna (avrundat till hela grader).
    public void SkrivUtVanligasteTemperatur()
    {
        // Steg 1: ta reda på lägsta och högsta temperaturen i hela grader.
        int lagsta = (int)Math.Round(HittaLagstaTemperatur(), MidpointRounding.AwayFromZero);
        int hogsta = (int)Math.Round(HittaHogstaTemperatur(), MidpointRounding.AwayFromZero);

        // Steg 2: en räknare för varje hel grad mellan lägsta och högsta.
        // Plats 0 = lagsta grader, plats 1 = lagsta + 1 grader osv.
        int[] antal = new int[hogsta - lagsta + 1];

        // Steg 3: gå igenom alla dagar och räkna.
        foreach (double temp in temperaturer)
        {
            int grader = (int)Math.Round(temp, MidpointRounding.AwayFromZero);
            antal[grader - lagsta]++;
        }

        // Steg 4: hitta det högsta antalet.
        int flest = 0;
        foreach (int a in antal)
        {
            if (a > flest)
            {
                flest = a;
            }
        }

        // Steg 5: skriv ut ALLA temperaturer som har det högsta antalet.
        Console.WriteLine($"Vanligaste temperaturen (avrundat, {flest} dagar):");
        for (int i = 0; i < antal.Length; i++)
        {
            if (antal[i] == flest)
            {
                Console.WriteLine($"  {i + lagsta} °C");
            }
        }
    }
}