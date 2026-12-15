using System.Text;

namespace GIK299_L2_Labbgrupp38;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Temperaturanalys maj = new Temperaturanalys();
        maj.SkrivUtAllaDagar();
                
        double medel = maj.BeraknaMedeltemperatur();
        Console.WriteLine($"Medeltemperatur: {medel:F1} °C");
        
    }
}