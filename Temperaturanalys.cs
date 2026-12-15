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
}